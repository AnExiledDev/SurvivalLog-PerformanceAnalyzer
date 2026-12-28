using Jint;
using Xunit;

namespace PerformanceAnalyzer.Tests;

/// <summary>
/// The game's web view never shows an element's title, so the panel writes the hint of whatever the pointer is on beside
/// the tabs.
/// </summary>
public class PanelHintTests
{
    // hover() moves the pointer onto something with that hint, or onto something without one.
    private const string HoverPage = """
        var over = [];
        var shadow;
        Node.prototype.attachShadow = function () {
          var found = {};
          return shadow = {
            activeElement: null,
            addEventListener: function (type, callback) { if (type === 'mouseover') over.push(callback); },
            querySelector: function (selector) { return found[selector] = found[selector] || new Node(selector); },
            querySelectorAll: function () { return []; }
          };
        };
        function hover(hint) {
          var owner = hint ? { getAttribute: function () { return hint; } } : null;
          over.forEach(function (callback) { callback({ target: { closest: function () { return owner; } } }); });
        }
        """;

    private readonly Engine _js = new();

    public PanelHintTests()
    {
        _js.Execute(PanelUiSizeTests.FakePage);
        _js.Execute(HoverPage);
        _js.Execute(PageTests.ToolkitApi());
        _js.Execute(PageTests.Web("format.js"));
        _js.Execute(PageTests.Web("panel.js"));
    }

    private string Hint() => _js.Evaluate("String(shadow.querySelector('#hint').textContent)").AsString();

    [Fact]
    public void Pointing_at_something_with_a_hint_shows_it()
    {
        _js.Execute("hover('Start counting again');");

        Assert.Equal("Start counting again", Hint());
    }

    [Fact]
    public void Moving_on_to_something_without_a_hint_clears_it()
    {
        _js.Execute("hover('Start counting again'); hover('');");

        Assert.Equal("", Hint());
    }
}
