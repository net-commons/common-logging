#region License

/*
 * Copyright © 2002-2026 the original author or authors.
 * 
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 * 
 *      http://www.apache.org/licenses/LICENSE-2.0
 * 
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

#endregion

using System;
using System.Collections.Specialized;
using Common.Logging.Simple;

namespace Common.Logging.Examples
{
    /// <summary>
    /// Shows how to configure Common.Logging from App.config and from code.
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Entry point.
        /// </summary>
        public static void Main()
        {
            // 1) the adapter is read from the <common/logging> section in App.config
            ILog log = LogManager.GetLogger(typeof(Program));
            log.Info("Configured from App.config");
            log.DebugFormat("Debug is enabled: {0}", log.IsDebugEnabled);
            log.Trace(m => m("Trace messages are only formatted when TRACE is enabled"));

            try
            {
                throw new InvalidOperationException("something went wrong");
            }
            catch (Exception ex)
            {
                log.Error("An exception was caught", ex);
            }

            // 2) the adapter can also be set from code, overriding App.config
            NameValueCollection properties = new NameValueCollection();
            properties["level"] = "WARN";
            properties["showLogName"] = "true";
            LogManager.Adapter = new ConsoleOutLoggerFactoryAdapter(properties);

            log = LogManager.GetLogger("CodeConfigured");
            log.Info("This message is filtered out");
            log.Warn("Configured from code");
        }
    }
}
