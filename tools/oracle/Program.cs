using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BasicTypes;
using BasicTypes.Dictionary;
using BasicTypes.Glosser;
using BasicTypes.NormalizerCode;
using BasicTypes.ParseDiscourse;
using Newtonsoft.Json;

namespace Oracle
{
    /// <summary>Records what the parser does, so that a port can be compared with it. See README.md.</summary>
    public static class Program
    {
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);

        public static int Main(string[] args)
        {
            TextWriter console = Console.Out;
            Console.SetOut(TextWriter.Null); // The parser is chatty.

            if (args.Length == 2 && args[0] == "dict")
            {
                console.WriteLine(WriteDictionaries(args[1]));
                return 0;
            }
            if (args.Length == 3 && args[0] == "run")
            {
                console.WriteLine(Run(args[1], args[2]));
                return 0;
            }
            console.WriteLine("oracle dict <out.json>\noracle run <in.json> <out.json>");
            return 1;
        }

        private static string WriteDictionaries(string path)
        {
            string[] words = Words.Dictionary.Keys.ToArray();
            string[] compounds = CompoundWords.Dictionary.Keys.ToArray();
            Write(path, new { words, wordGlosses = Words.Glosses, compounds, compoundGlosses = CompoundWords.Glosses });
            return words.Length + " words, " + compounds.Length + " compounds";
        }

        private static string Run(string input, string output)
        {
            var cases = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(File.ReadAllText(input, Utf8));
            var normalizers = new Dictionary<string, Normalizer>();
            var results = new List<object>();
            int count = 0;
            foreach (Dictionary<string, string> c in cases)
            {
                string id = c["id"], mode = c["dialect"], numbers = c["numbers"], text = c["text"];
                Dialect dialect = MakeDialect(mode, numbers);
                Normalizer normalizer;
                if (!normalizers.TryGetValue(mode + numbers, out normalizer))
                {
                    normalizers[mode + numbers] = normalizer = new Normalizer(dialect);
                }
                string[] split = new SentenceSplitter(dialect).ParseIntoNonNormalizedSentences(text);
                object[] sentences = split.Select(s => Sentence(s, mode, numbers, dialect, normalizer)).ToArray();
                count += sentences.Length;
                results.Add(new { id, dialect = mode, numbers, text, sentences });
            }
            Write(output, results);
            return cases.Count + " cases, " + count + " sentences";
        }

        private static object Sentence(string s, string mode, string numbers, Dialect dialect, Normalizer normalizer)
        {
            string n;
            try { n = normalizer.NormalizeText(s); }
            catch (Exception e) { return new { s, n = Refused(e) }; }

            Sentence parsed;
            try { parsed = new ParserUtils(dialect).ParsedSentenceFactory(n, s); }
            catch (Exception e) { return new { s, n, p = Refused(e), m = e.Message }; }

            Func<bool, string> gloss = withPos =>
            {
                Dialect english = MakeDialect(mode, numbers);
                english.TargetGloss = "en";
                english.GlossWithFallBacks = true;
                Sentence again = new ParserUtils(english).ParsedSentenceFactory(n, s);
                return new GlossMaker().GlossOneSentence(withPos, again, english);
            };
            return new
            {
                s,
                n,
                g = Try(() => parsed.ToString("g", dialect)),
                b = Try(() => parsed.ToString("b", dialect)),
                h = Try(() => parsed.ToString("html", dialect)),
                e = Try(() => gloss(false)),
                ep = Try(() => gloss(true))
            };
        }

        private static Dialect MakeDialect(string mode, string numbers)
        {
            Dialect dialect = mode == "strict" ? Dialect.WordProcessorRules : Dialect.LooseyGoosey;
            dialect.NumberType = numbers;
            return dialect;
        }

        private static string Refused(Exception e) { return "!" + e.GetType().Name; }

        private static string Try(Func<string> render)
        {
            try { return render(); }
            catch (Exception e) { return Refused(e); }
        }

        private static void Write(string path, object value)
        {
            File.WriteAllText(path, JsonConvert.SerializeObject(value), Utf8);
        }
    }
}
