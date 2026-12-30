# Oracle

A small console program around the original parser. It records what the parser does with a text,
so that a port to another language can be checked against it. The
[TypeScript port](https://github.com/matthewdeanmartin/tokipona) is.

It compiles the 2014 sources in `BasicTypes` as they are. Nothing in them was changed, and it needs
neither Visual Studio nor a package restore, because the libraries are in `packages`.

You need Windows and the .NET SDK, with the .NET Framework 4.8 targeting pack.

```
dotnet build tools/oracle -c Release
tools\oracle\bin\Release\net48\oracle.exe dict dictionaries.json
tools\oracle\bin\Release\net48\oracle.exe run questions.json answers.json
```

`questions.json` is a list of texts:

```json
[{ "id": "any name", "text": "mi moku. sina moku.", "dialect": "loose", "numbers": "Body" }]
```

`dialect` is `loose` or `strict`. `numbers` is `Body`, `Stupid`, `Half Stupid` or `Poman`.

In the answers every sentence has `s` (as split from the text), `n` (normalized), `g` (parsed and
echoed), `b` (brackets), `h` (html), `e` (English gloss) and `ep` (gloss with parts of speech).
A value like `!TpSyntaxException` means that the parser refused. If parsing itself failed, `p` has
the exception and `m` its message.

The parser picks a random meaning for each word. `FirstMeaning.cs` makes that the first meaning,
without touching the original code.
