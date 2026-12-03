---
uid: Toolkit.Controls.BlazorWebView
---

# BlazorWebView

`BlazorWebView` hosts Razor components (Blazor Hybrid) in an Uno Platform app. The components run in the app's .NET process, not in WebAssembly, and render into an embedded `WebView2`. Native UI and components can share services and state.

The programming model is the one of .NET MAUI's `BlazorWebView`: the same host page, root components and events, so existing Razor components and Razor class libraries (including third-party component suites) can be reused.

The control ships in its own package, `Uno.Toolkit.WinUI.BlazorWebView`, so the ASP.NET Core dependencies stay out of `Uno.Toolkit.WinUI`.

## Platform support

| Platform | Mode | Content served from |
|---|---|---|
| Android | Blazor Hybrid | `https://0.0.0.1/`, intercepted in the native web view |
| iOS | Blazor Hybrid | `http://127.0.0.1:{port}/`, an in-process server bound to the loopback interface |
| Desktop (macOS, Windows, Linux) | Blazor Hybrid | `http://127.0.0.1:{port}/` |
| WebAssembly | Fallback | `FallbackSource`, typically a published Blazor WebAssembly app |
| Windows App SDK | Not supported yet | The control shows a message |

On Linux, the web view requires WebKitGTK (`libwebkit2gtk-4.1`) and an X11 session, as for any `WebView2` on Uno Platform.

## Setup

1. Reference the `Uno.Toolkit.WinUI.BlazorWebView` package and enable the `WebView` Uno feature.
1. Add the Razor SDK to the app project, on top of the Uno SDK. It compiles `.razor` files and gathers the static web assets (the host page, `_content/` files of Razor class libraries, scoped CSS bundles and `_framework/blazor.webview.js`), which the package then includes in the app for each platform.

   ```xml
   <Project Sdk="Uno.Sdk">
     <Sdk Name="Microsoft.NET.Sdk.Razor" />
     <PropertyGroup>
       <UnoFeatures>
         SkiaRenderer;
         WebView;
       </UnoFeatures>
     </PropertyGroup>
   </Project>
   ```

1. Add the host page, `wwwroot/index.html`. It is the same page as in a .NET MAUI Blazor app:

   ```html
   <!DOCTYPE html>
   <html>
   <head>
       <meta charset="utf-8" />
       <base href="/" />
       <link rel="stylesheet" href="MyApp.styles.css" />
   </head>
   <body>
       <div id="app">Loading...</div>
       <script src="_framework/blazor.webview.js" autostart="false"></script>
   </body>
   </html>
   ```

1. Register the services the components need, and hand them to the control through `BlazorWebView.DefaultServices` (or per instance with `Services`):

   ```csharp
   var services = new ServiceCollection();
   services.AddUnoBlazorWebView();
   #if DEBUG
   services.AddBlazorWebViewDeveloperTools();
   #endif
   services.AddSingleton<MyAppState>(); // services shared with native UI

   BlazorWebView.DefaultServices = services.BuildServiceProvider();
   ```

## Usage

```xml
xmlns:utu="using:Uno.Toolkit.UI"
xmlns:components="using:MyApp.Components"
...
<utu:BlazorWebView HostPage="wwwroot/index.html">
    <utu:BlazorWebView.RootComponents>
        <utu:RootComponent Selector="#app"
                           ComponentType="components:Main" />
    </utu:BlazorWebView.RootComponents>
</utu:BlazorWebView>
```

`ComponentType` takes a type name, as `Style.TargetType` does: WinUI XAML has no `{x:Type}`, so .NET MAUI's `ComponentType="{x:Type local:Main}"` becomes `ComponentType="local:Main"`.

The XAML compiler cannot see components the Razor compiler generates in the same project. Put the root component in a Razor class library, or add it from code:

```csharp
MyBlazorWebView.RootComponents.Add(new RootComponent { Selector = "#app", ComponentType = typeof(Main) });
```

Pages compiled in the app itself can still be routed to: list the app's assembly in the router's `AdditionalAssemblies`.

### Calling into the components from native UI

`TryDispatchAsync` runs code with the components' scoped services, for instance to navigate:

```csharp
await MyBlazorWebView.TryDispatchAsync(services =>
    services.GetRequiredService<NavigationManager>().NavigateTo("counter"));
```

### Links

Links within the app origin open in the web view; others open in the system browser. Handle `UrlLoading` to change that:

```csharp
MyBlazorWebView.UrlLoading += (s, e) =>
{
    if (e.Url.Host == "docs.example.com")
    {
        e.UrlLoadingStrategy = UrlLoadingStrategy.OpenInWebView;
    }
};
```

Links with `target="_blank"` always open in the system browser.

### WebAssembly

On WebAssembly the app already runs in a browser and Blazor Hybrid is not available. Set `FallbackSource` to the address of a published Blazor WebAssembly app served next to the Uno app; relative addresses are resolved against the page hosting the Uno app. `IsHybridSupported` is `false` there.

```xml
<utu:BlazorWebView FallbackSource="blazor/index.html" />
```

The fallback is never loaded when the Uno app itself runs inside a frame, so an address that a server answers with the Uno app's own page cannot nest the app inside itself.

## Properties

| Property | Type | Description |
|---|---|---|
| `HostPage` | `string` | Path of the HTML page hosting the components, relative to the app package. Its folder is the content root. Defaults to `wwwroot/index.html`. |
| `StartPath` | `string` | Path the Blazor router navigates to once the components are loaded. Defaults to `/`. |
| `RootComponents` | `RootComponentsCollection` | The root components to render (`Selector`, `ComponentType`, optional `Parameters`). |
| `Services` | `IServiceProvider` | Services available to the components. Defaults to `DefaultServices`. |
| `FallbackSource` | `string` | Address loaded where Blazor Hybrid is not available (WebAssembly). |
| `WebView` | `WebView2` | The web view rendering the content (read-only). |
| `DefaultServices` (static) | `IServiceProvider` | Services used by every `BlazorWebView` that does not set `Services`. |
| `IsHybridSupported` (static) | `bool` | Whether the components run in-process on the current platform. |

## Events

| Event | Description |
|---|---|
| `UrlLoading` | Raised when the content navigates to a URL. Set `UrlLoadingStrategy` to `OpenInWebView`, `OpenExternally` or `CancelLoad`. |
| `BlazorWebViewInitializing` | Raised before the web view is initialized. |
| `BlazorWebViewInitialized` | Raised after the web view is initialized and before any component renders. Gives access to the `WebView2` and the origin the content is served from. |

## Methods

| Method | Description |
|---|---|
| `TryDispatchAsync(Action<IServiceProvider>)` | Runs code with the components' scoped services. Returns `false` when Blazor is not running. |
| `CreateFileProvider(string)` | Creates the provider the host page and static files are read from. Override it to serve content from elsewhere. |

## Limitations

- Unloading the control stops the Blazor app; it starts again when the control is loaded again, so component state is not preserved.
- Static web assets are not hot reloaded.
- The Windows App SDK target is not supported yet.
- On iOS and desktop, content is served from a server bound to `127.0.0.1` on a random port. It only serves the app's static files: messages between .NET and the components never go through it.
