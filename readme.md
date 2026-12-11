# Common.Logging .NET

## Project Build Status
[![build](https://github.com/net-commons/common-logging/actions/workflows/build.yml/badge.svg)](https://github.com/net-commons/common-logging/actions/workflows/build.yml)

## Introduction

Provides a simple logging abstraction to switch between different logging implementations.
There is current support for log4net, NLog, Microsoft Application Insights, Microsoft Event Tracing for Windows, and Serilog.

All packages target `net481`, `netstandard2.0` and `net10.0`.

| Package | Logging library |
|---|---|
| Common.Logging.Core | |
| Common.Logging | |
| Common.Logging.Log4Net | log4net 3.x |
| Common.Logging.NLog | NLog 5.x / 6.x |
| Common.Logging.Serilog | Serilog 4.x |
| Common.Logging.ApplicationInsights | Microsoft.ApplicationInsights 2.x |
| Common.Logging.ETWLogger | System.Diagnostics.Tracing |
| Common.Logging.MultipleLogger | |

On .NET (Core) the `app.config` sections are read using System.Configuration.ConfigurationManager.

Additionally Common.Logging comes with a set of base classes making the integration of any log system a breeze.

See also

* [Github Repo](http://github.com/net-commons/common-logging)
* [Project Website](http://net-commons.github.io/common-logging)
* [NuGet](https://www.nuget.org/packages/Common.Logging/): `Install-Package Common.Logging` 

## Console Quickstart
This demonstrates how to configure your app to log using the built in Common.Logging console adapter.

### 1) Install Common.Logging via NuGet
Either open the Package Management Console and enter the following or use the built-in GUI

NuGet: `PM> Install-Package Common.Logging` 

### 2) Register and configure Common.Logging
Then add the relevant sections to your `app.config` or `web.config`:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<configuration>

  <configSections>
    <sectionGroup name="common">
      <section name="logging" type="Common.Logging.ConfigurationSectionHandler, Common.Logging" />
    </sectionGroup>
  </configSections>

  <common>
    <logging>
      <factoryAdapter type="Common.Logging.Simple.ConsoleOutLoggerFactoryAdapter, Common.Logging">
        <arg key="level" value="INFO" />
        <arg key="showLogName" value="true" />
        <arg key="showDateTime" value="true" />
        <arg key="dateTimeFormat" value="yyyy/MM/dd HH:mm:ss:fff" />
      </factoryAdapter>
    </logging>
  </common>

</configuration>
```

## NLog Quickstart
Install the NLog adapter:

    PM> Install-Package Common.Logging.NLog

The app config should then have a common logging section like below.

```xml
<common>
    <logging>
      <factoryAdapter type="Common.Logging.NLog.NLogLoggerFactoryAdapter, Common.Logging.NLog">
    	<arg key="configType" value="INLINE" />
      </factoryAdapter>
    </logging>
</common>

<nlog xmlns="http://www.nlog-project.org/schemas/NLog.xsd" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
...
</nlog>
```

## Application Insights Quickstart
Install the Application Insights adapter:

    PM> Install-Package Common.Logging.ApplicationInsights

The app config should then have an Application Insights section like below. Be sure to set the InstrumentationKey with your InstrumentationKey retrieved from Application Insights portal https://portal.azure.com.

```xml
<common>
    <logging>
      <factoryAdapter type="Common.Logging.ApplicationInsights.ApplicationInsightsLoggerFactoryAdapter, Common.Logging.ApplicationInsights">
    	<arg key="InstrumentationKey" value="[YOUR APPLICATION INSIGHTS INSTRUMENTATION KEY]" />
      </factoryAdapter>
    </logging>
</common>
```

See module documentation and [Source Forge](http://netcommon.sf.net/) for other factoryAdapters and their configuration values


## Solution Layout

* **src** contains the source code for Common.Logging and the Common.Logging.XXXX adapters
* **test** contains the unit and integration tests
* **examples** contains a sample console application
* **doc** contains reference documentation

The Common Infrastructure Libraries for .NET are released under the terms of the Apache Software License (see [license.txt](license.txt)).


## Building

Requirements:

* [.NET 10 SDK](https://dotnet.microsoft.com/download) (see `global.json`)
* Windows with the .NET Framework 4.8.1 targeting pack to build and test the `net481` targets
* Visual Studio 2026, or Visual Studio 2022 17.14+ for the `net481`/`netstandard2.0` targets (use the `dotnet` CLI for `net10.0`)

Steps:

* Clone the [GitHub repository](https://github.com/net-commons/common-logging)
* [Optional] Add the strong name key `common.net.snk` to the repository root. Without it the assemblies are not signed.
* Build, test and pack: `build.cmd` (or `.\build.ps1`). Packages are written to `artifacts\packages`.

Alternatively use the `dotnet` CLI directly, e.g. `dotnet build Common.Logging.sln -c Release` and `dotnet test Common.Logging.sln -c Release`.
