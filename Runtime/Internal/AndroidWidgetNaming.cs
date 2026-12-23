namespace TappGo.Widgets.Internal
{
    /// <summary>
    /// How the Android widget provider staged for a campaign is named — shared by the build hook that writes
    /// the Java class and the runtime call that names it to the SDK.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Android needs one <c>AppWidgetProvider</c> subclass per widget, and the SDK's pin-widget calls take the
    /// provider's class. Deriving the name from the widget id, rather than from its position in the settings,
    /// is what lets <see cref="TappWidgets.RequestPin"/> name it without remembering anything: the id the host
    /// passes is the id the class was staged for.
    /// </para>
    /// <para>
    /// Changing this after a release orphans the widget the player already placed — the launcher keeps a
    /// component name, and a renamed class is a different component.
    /// </para>
    /// </remarks>
    internal static class AndroidWidgetNaming
    {
        /// <summary>The Java package every staged provider lives in.</summary>
        internal const string Package = "com.tappgo.unity";

        /// <summary>The simple class name for a widget id: <c>TappWidgetProvider_a9bd63a1_2849_…</c>.</summary>
        internal static string ClassName(string widgetId)
        {
            return "TappWidgetProvider_" + (widgetId ?? "").Replace('-', '_');
        }

        /// <summary>The fully qualified name the SDK resolves with <c>Class.forName</c>.</summary>
        internal static string QualifiedName(string widgetId)
        {
            return Package + "." + ClassName(widgetId);
        }

        /// <summary>
        /// Marks what this package staged for <see cref="TappWidgetsSettings.androidContinuedWidgetClass"/> —
        /// the <c>&lt;meta-data&gt;</c> name on its receiver, and part of the first line of its Java file.
        /// </summary>
        /// <remarks>
        /// That class lives in a package the host chose, so neither the <see cref="Package"/> prefix nor a file
        /// name can tell it from the host's own; this marker is the only thing the build hook removes it by.
        /// </remarks>
        internal const string ContinuedMarker = "com.tappgo.unity.CONTINUED_WIDGET";

        /// <summary>Why a continued class with no widget id is refused: it serves the first one.</summary>
        private const string ContinuedWithoutWidgetProblem =
            "androidContinuedWidgetClass is set but widgetIds is empty; the continued widget serves the first " +
            "widget id. Add the widget id it served in Project Settings → Tapp → Widgets.";

        /// <summary>The packages a continued class may not be in: the native SDK's, and this package's own.</summary>
        private static readonly string[] TappPackages = { "com.tappgo.sdk", Package };

        private static readonly System.Collections.Generic.HashSet<string> JavaKeywords =
            new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)
            {
                "abstract", "assert", "boolean", "break", "byte", "case", "catch", "char", "class", "const",
                "continue", "default", "do", "double", "else", "enum", "extends", "final", "finally", "float",
                "for", "goto", "if", "implements", "import", "instanceof", "int", "interface", "long", "native",
                "new", "package", "private", "protected", "public", "return", "short", "static", "strictfp",
                "super", "switch", "synchronized", "this", "throw", "throws", "transient", "try", "void",
                "volatile", "while", "true", "false", "null", "_",
            };

        /// <summary>
        /// <see cref="TappWidgetsSettings.androidContinuedWidgetClass"/> as the host typed it, trimmed — or
        /// <c>null</c> when it is blank: nothing is continued.
        /// </summary>
        private static string Continued(string field)
        {
            return string.IsNullOrWhiteSpace(field) ? null : field.Trim();
        }

        /// <summary>
        /// The continued provider class serving <paramref name="widgetId"/>, or <c>null</c>: only the first of
        /// <paramref name="widgetIds"/> has one, like the iOS kinds, and only when <paramref name="field"/> names
        /// it. The build stages it by this, and <see cref="TappWidgets.PlacedCount"/> counts it by this.
        /// </summary>
        internal static string ContinuedProvider(System.Collections.Generic.IReadOnlyList<string> widgetIds, string field, string widgetId)
        {
            return widgetIds.Count > 0 && widgetIds[0] == widgetId ? Continued(field) : null;
        }

        /// <summary>
        /// Why <paramref name="field"/> cannot be staged as the host's continued provider class, or <c>null</c> when
        /// it can, or when it is blank.
        /// </summary>
        /// <remarks>
        /// It becomes a Java source file, its <c>package</c> line and a manifest receiver, so it has to be a
        /// top-level class in a named package, spelled in ASCII identifiers. It may not be in the SDK's or this
        /// package's packages: there it would collide with, or be removed as, a class Tapp stages itself. And it
        /// serves the first widget id, so there has to be one.
        /// </remarks>
        internal static string ContinuedProblem(string field, int widgetCount)
        {
            var name = Continued(field);
            if (name == null)
            {
                return null;
            }

            if (widgetCount == 0)
            {
                return ContinuedWithoutWidgetProblem;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(name, @"^[A-Za-z_][A-Za-z0-9_]*(\.[A-Za-z_][A-Za-z0-9_]*)+$"))
            {
                return $"androidContinuedWidgetClass \"{name}\" is not a fully qualified Java class name. Set it to " +
                       "the receiver class your earlier build declared in its AndroidManifest.xml, package included, " +
                       "e.g. com.tapp.tapp.widget.glance.UnityGlanceWidgetReceiver.";
            }

            foreach (var part in name.Split('.'))
            {
                if (JavaKeywords.Contains(part))
                {
                    return $"androidContinuedWidgetClass \"{name}\" contains \"{part}\", a Java keyword, so no class " +
                           "can have that name. Copy the receiver class from your earlier build's AndroidManifest.xml.";
                }
            }

            foreach (var package in TappPackages)
            {
                if (name.StartsWith(package + ".", System.StringComparison.Ordinal))
                {
                    return $"androidContinuedWidgetClass \"{name}\" is in {package}, one of Tapp's own packages, where " +
                           "the build stages its own classes. Set it to the receiver class your earlier build " +
                           "declared, or leave it empty.";
                }
            }

            return null;
        }
    }
}
