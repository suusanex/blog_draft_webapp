// 指定の評価原稿に対する生成結果を検査する。自然な言い換えや確度は別途目視する。
if (args.Length != 2)
{
    Console.Error.WriteLine("Usage: check.cs draft.md titles.md");
    return 2;
}

var draft = File.ReadAllText(args[0]);
var titles = File.ReadAllText(args[1]).ReplaceLineEndings("\n");
var errors = new List<string>();
string[] anchors = ["Slider", "Minimum", "Maximum", "TickFrequency", "LargeChange", "SmallChange",
    "0.1", "クリック", "キーボード",
    "https://learn.microsoft.com/ja-jp/dotnet/api/system.windows.controls.slider?view=windowsdesktop-10.0"];
foreach (var anchor in anchors)
{
    if (!draft.Contains(anchor)) errors.Add($"Missing draft anchor: {anchor}");
    if (titles.Contains(anchor)) errors.Add($"Unexpected draft anchor in titles: {anchor}");
}

if (draft.Contains("<Slider")) errors.Add("Unexpected markup example");
var proposals = titles.Split("\n---\n");
var headings = new HashSet<string>();
foreach (var proposal in proposals)
{
    var lines = proposal.Trim().Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
    if (lines.Length < 2 || !headings.Add(lines[0])) errors.Add("Missing title, introduction or duplicate title");
}
if (proposals.Length != 3) errors.Add("Expected three proposals");
if (!titles.Contains("室温")) errors.Add("Missing article topic");
foreach (var error in errors) Console.Error.WriteLine(error);
return errors.Count == 0 ? 0 : 1;
