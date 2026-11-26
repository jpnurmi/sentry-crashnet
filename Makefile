# Path to a sentry-dotnet checkout, ../sentry-dotnet by default
SentryDotnet ?= $(abspath ../sentry-dotnet)
export SentryDotnet

# Skip the Android, iOS and Mac Catalyst targets of the referenced Sentry project
export NO_MOBILE ?= true

ifeq ($(OS),Windows_NT)
EXE := .exe
endif

HINT = { echo "warning: SentryDotnet=$(SentryDotnet) must point to a sentry-dotnet checkout with crash reporter support" >&2; exit 1; }

.PHONY: build run publish run-aot native clean

build:
	dotnet build || $(HINT)

run: build
	-dotnet run --no-build

publish:
	dotnet publish -o publish || $(HINT)

run-aot: publish
	-./publish/Sentry.Crash.NET$(EXE)

native:
	pwsh $(SentryDotnet)/scripts/build-sentry-native.ps1

clean:
	rm -rf bin obj publish
