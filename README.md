# Nop.Plugin.Misc.LocalizationFallback

A nopCommerce plugin that uses a configured fallback language when a locale string resource is missing for the current UI language.

## Problem

nopCommerce stores translated text in the `LocaleStringResource` table. When a resource key exists for English but not for Icelandic (or any other language), the storefront and admin UI typically show the raw resource key instead of readable text.

This is common when:

- A new plugin is installed and only registers resources for one language
- Translations are added gradually across languages
- Third-party plugins ship incomplete locale coverage

## Solution

When a resource is missing for the active language, this plugin looks up the same resource in a configured fallback language before giving up.

Example: the store UI is Icelandic (`is-IS`), fallback is English (`en-US`), and a button label exists only in English. The user sees the English label instead of `Plugins.Widgets.Something.ButtonText`.

Fallback applies to:

- `GetLocaleStringResourceByName` / `GetLocaleStringResourceByNameAsync`
- `GetResourceAsync` (the method most views and services call)

If the resource is still missing in both languages, nopCommerce behaves as before (typically returning the resource key).

## Requirements

- nopCommerce **4.90**
- .NET **9.0**

## Installation

1. Build or download the plugin package (`Nop.Plugin.Misc.LocalizationFallback.zip`).
2. Copy the contents to your nopCommerce `Plugins` folder, or upload the package through **Admin → Configuration → Local plugins**.
3. Restart the application.
4. Go to **Admin → Configuration → Local plugins**, find **Localization fallback**, and click **Install**.

## Configuration

1. After installation, open the plugin configuration page (**Configure** on the plugin list, or **Admin → Configuration → Local plugins → Localization fallback → Configure**).
2. Choose a **Fallback language**.
   - Select a store language (for example English) to enable fallback.
   - Select **None** to disable fallback (`FallbackLanguageId = 0`).
3. Click **Save**.

Settings support per-store scope via the standard nopCommerce store-scope selector at the top of the configuration page.

### Recommended setup

| UI language | Fallback language | Use case |
|-------------|-------------------|----------|
| Icelandic (`is-IS`) | English (`en-US`) | Show English text when Icelandic translation is missing |
| Any secondary language | Primary store language | Gradual translation rollout |

Choose a fallback language that has the most complete resource coverage—usually your primary or default store language.

## How it works

The plugin registers `LocalizationFallbackService`, which subclasses nopCommerce's `LocalizationService` and replaces `ILocalizationService` in DI (`NopStartup`, order 16384).

For each lookup:

1. Resolve the resource for the requested language.
2. If not found, and a fallback language is configured (and different from the requested language), resolve the resource for the fallback language.
3. If still not found, return the normal nopCommerce result.

No core files are modified.

## Building from source

This project follows the shared **Common + version folder** layout used by other Status nopCommerce plugins.

```
Nop.Plugin.Misc.LocalizationFallback/
├── Common/                 # Shared plugin code
├── 4.90/                   # nopCommerce 4.90 project and solution
├── BuildHelper/
├── Directory.Build.props
├── build-all.cmd
└── build-version.cmd
```

### Prerequisites

- nopCommerce 4.90 source (referenced by the solution for build/IntelliSense)
- .NET 9 SDK
- [nopPackager](../nopPackager/) (for creating installable zip packages)

### Build a single version

```cmd
build-version.cmd 4.90
```

Output is written to `4.90\_build\release\`.

### Build and package

```cmd
build-all.cmd
```

This runs nopPackager and produces:

- `nopPackage\Nop.Plugin.Misc.LocalizationFallback.zip`
- `nopPackage\4.90\Nop.Plugin.Misc.LocalizationFallback.zip`

## Uninstall

Uninstall from **Admin → Configuration → Local plugins**. This removes plugin settings and locale resources registered by the plugin.

Disabling fallback without uninstalling: set **Fallback language** to **None** and save.

## Versioning

Plugin version is defined in `Directory.Build.props` and synced to `plugin.json` during packaging.

## Author

**Status ehf** — [www.status.is](http://www.status.is)

Repository: [github.com/biggik/Nop.Plugin.Misc.LocalizationFallback](https://github.com/biggik/Nop.Plugin.Misc.LocalizationFallback/)
