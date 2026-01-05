using System;
using System.Text;
using Markdig;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace project_manager.Services;

public class MarkdownRenderService
{
    public string RenderToFormattedText(string markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
        {
            return "预览区域\n\n在左侧编辑器输入内容...";
        }

        var document = Markdown.Parse(markdown);
        var sb = new StringBuilder();

        foreach (var block in document)
        {
            RenderBlock(block, sb);
        }

        return sb.ToString();
    }

    private void RenderBlock(Block block, StringBuilder sb)
    {
        switch (block)
        {
            case HeadingBlock heading:
                var level = heading.Level;
                var prefix = new string('=', 7 - level); // Level 1 = ======, Level 2 = =====, etc.
                sb.AppendLine($"\n{prefix} {GetInlineText(heading.Inline)} {prefix}\n");
                break;

            case ParagraphBlock paragraph:
                sb.AppendLine(GetInlineText(paragraph.Inline));
                sb.AppendLine();
                break;

            case ListBlock list:
                RenderList(list, sb, 0);
                sb.AppendLine();
                break;

            case CodeBlock code:
                sb.AppendLine("\n【代码块】");
                sb.AppendLine("─────────────────────");
                foreach (var line in code.Lines)
                {
                    sb.AppendLine($"  {line}");
                }
                sb.AppendLine("─────────────────────\n");
                break;

            case QuoteBlock quote:
                sb.AppendLine("\n┃ 引用：");
                foreach (var subBlock in quote)
                {
                    var quoteText = GetBlockText(subBlock);
                    foreach (var line in quoteText.Split('\n'))
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                            sb.AppendLine($"┃ {line}");
                    }
                }
                sb.AppendLine();
                break;

            case ThematicBreakBlock:
                sb.AppendLine("\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");
                break;

            default:
                sb.AppendLine(GetBlockText(block));
                sb.AppendLine();
                break;
        }
    }

    private void RenderList(ListBlock list, StringBuilder sb, int indent)
    {
        var index = 1;
        foreach (ListItemBlock item in list)
        {
            var prefix = list.IsOrdered ? $"{index}." : "•";
            var indentStr = new string(' ', indent * 2);

            var itemText = GetBlockText(item);
            var lines = itemText.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            if (lines.Length > 0)
            {
                sb.AppendLine($"{indentStr}{prefix} {lines[0]}");
                for (int i = 1; i < lines.Length; i++)
                {
                    sb.AppendLine($"{indentStr}   {lines[i]}");
                }
            }

            // Handle nested lists
            foreach (var subBlock in item)
            {
                if (subBlock is ListBlock nestedList)
                {
                    RenderList(nestedList, sb, indent + 1);
                }
            }

            index++;
        }
    }

    private string GetInlineText(ContainerInline? inline)
    {
        if (inline == null) return string.Empty;

        var sb = new StringBuilder();
        foreach (var child in inline)
        {
            switch (child)
            {
                case LiteralInline literal:
                    sb.Append(literal.Content);
                    break;

                case EmphasisInline emphasis:
                    var emphasisText = GetInlineText(emphasis);
                    if (emphasis.DelimiterCount == 2) // Bold
                        sb.Append($"【{emphasisText}】");
                    else // Italic
                        sb.Append($"《{emphasisText}》");
                    break;

                case CodeInline code:
                    sb.Append($"`{code.Content}`");
                    break;

                case LinkInline link:
                    var linkText = GetInlineText(link);
                    sb.Append($"{linkText} ({link.Url})");
                    break;

                case LineBreakInline:
                    sb.AppendLine();
                    break;

                default:
                    if (child is ContainerInline container)
                        sb.Append(GetInlineText(container));
                    break;
            }
        }
        return sb.ToString();
    }

    private string GetBlockText(Block block)
    {
        var sb = new StringBuilder();

        if (block is LeafBlock leafBlock && leafBlock.Inline != null)
        {
            return GetInlineText(leafBlock.Inline);
        }

        if (block is ContainerBlock containerBlock)
        {
            foreach (var subBlock in containerBlock)
            {
                sb.Append(GetBlockText(subBlock));
            }
        }

        return sb.ToString();
    }
}
