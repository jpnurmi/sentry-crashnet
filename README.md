# sentry-crashnet

A minimal Avalonia app for testing [sentry-dotnet](https://github.com/getsentry/sentry-dotnet) + [sentry-desktop-crash-reporter](https://github.com/getsentry/sentry-desktop-crash-reporter).

![Screenshot](.github/screenshot.png)

## Usage

The app references a local sentry-dotnet checkout, `../sentry-dotnet` by default:

```sh
export SentryDotnet=/path/to/sentry-dotnet
```

| Command        | Description                                                  |
|----------------|--------------------------------------------------------------|
| `make run`     | Run with JIT, managed crashes only                           |
| `make run-aot` | Publish and run with Native AOT, managed and native crashes  |
| `make native`  | Build sentry-native in the checkout, required for Native AOT |
| `make clean`   | Remove build outputs                                         |
