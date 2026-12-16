__TAPP_CONTINUED_MARKER_LINE__
//
//  __TAPP_CONTINUED_NAME__.java
//  The widget an earlier build of this app shipped, continued for the campaign __TAPP_WIDGET_ID__
//
//  GENERATED — do not edit in your Gradle project, and do not delete the first line: it is how the Tapp
//  build hook knows this file is its own. Staged on every build from Project Settings → Tapp → Continue an
//  earlier widget (Android), and removed when that field changes or is cleared.
//
//  Android knows a placed widget by its receiver class, and the earlier build declared it under this name.
//  This class keeps those widgets on players' Home Screens: it is a second provider for the same campaign,
//  hidden from the widget picker. The standard provider, __TAPP_PROVIDER_CLASS__, is
//  what the picker offers and what TappWidgets.RequestPin names.
//
//  It configures the SDK before it serves, once per process. A widget kept across the update lands on a
//  device this SDK was never configured on, where the SDK draws nothing until something configures it, and
//  the game configures it only when it runs. What it sends is what Tapp.Configure() sends on Android, so the
//  game's own call later in the same process names the same widget ids and finds the configuration already
//  in place. Only a player who had the earlier widget can have one on this receiver.
//
//  It also redraws its widgets on MY_PACKAGE_REPLACED. After an update the system's APPWIDGET_UPDATE can go
//  undelivered (seen on a Galaxy S25 Ultra, Android 17), which leaves the SDK's loading card up until the game
//  runs. Where both arrive, the widgets are drawn twice with the same content. If the SDK's own provider comes
//  to handle MY_PACKAGE_REPLACED, this redraw and its manifest action can go.
//
//  Tokens substituted at stage time (the hook fails the build if any survives):
//    __TAPP_CONTINUED_PACKAGE__   the package of the class the earlier build declared
//    __TAPP_CONTINUED_NAME__   the class itself
//    __TAPP_PROVIDER_CLASS__   the standard provider of the same campaign
//    __TAPP_WIDGET_ID__   the campaign it serves: the first widget id
//    __TAPP_CONFIGURE_JSON__   what it configures the SDK with
//

package __TAPP_CONTINUED_PACKAGE__;

public final class __TAPP_CONTINUED_NAME__ extends com.tappgo.sdk.TappWidgetProvider {
    private static final String CONFIGURATION = "__TAPP_CONFIGURE_JSON__";

    /** Whether this process has configured from here. A receiver is called on the main thread only. */
    private static boolean configured;

    @Override
    public void onReceive(android.content.Context context, android.content.Intent intent) {
        if (android.content.Intent.ACTION_MY_PACKAGE_REPLACED.equals(intent.getAction())) {
            redrawAfterUpdate(context);
            return;
        }
        configureOnce(context);
        super.onReceive(context, intent);
    }

    /**
     * What the system's update broadcast would have done: draw every widget placed on this receiver. Every
     * player's process runs this once per update; with none placed it only counts them.
     */
    private void redrawAfterUpdate(android.content.Context context) {
        try {
            android.appwidget.AppWidgetManager manager = android.appwidget.AppWidgetManager.getInstance(context);
            int[] placed = manager.getAppWidgetIds(new android.content.ComponentName(context, getClass()));
            if (placed.length == 0) {
                return;
            }
            configureOnce(context);
            onUpdate(context, manager, placed);
        } catch (Throwable error) {
            android.util.Log.w("Tapp", "[Tapp] The continued widget could not redraw after the update.", error);
        }
    }

    private static void configureOnce(android.content.Context context) {
        if (configured) {
            return;
        }
        configured = true;
        try {
            String core = com.tappgo.sdk.bridge.TappBridge.configure(context.getApplicationContext(), CONFIGURATION);
            String widgets = com.tappgo.sdk.bridge.TappWidgetsBridge.configure();
            if (!core.contains("\"ok\":true") || !widgets.contains("\"ok\":true")) {
                android.util.Log.w("Tapp", "[Tapp] The continued widget could not configure the SDK: " + core + " " + widgets);
            }
        } catch (Throwable error) {
            android.util.Log.w("Tapp", "[Tapp] The continued widget could not configure the SDK.", error);
        }
    }
}
