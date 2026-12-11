#region License

/*
 * Copyright © 2002-2007 the original author or authors.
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

using System.Security;
using Common.TestUtil;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Common.Logging.Serilog
{
    /// <summary>
    /// Test for the Serilog implementation of ILog 
    /// </summary>
    /// <author>Aaron Mell</author>
    [TestFixture]
    public class SerilogTests : ILogTestsBase
    {
        protected override ILoggerFactoryAdapter GetLoggerFactoryAdapter()
        {
            return new SerilogLoggerFactoryAdapter(new Common.Logging.Configuration.NameValueCollection());
        }

        /// <summary>
        /// Serilog lacks <see cref="AllowPartiallyTrustedCallersAttribute"/> 
        /// and therefore needs full trust environments.
        /// </summary>
        protected override string CompliantTrustLevelName
        {
            get
            {
                return SecurityTemplate.PERMISSIONSET_FULLTRUST;
            }
        }

        [Test]
        public void AssertDefaultSettings()
        {
            ILog log = LogManager.GetLogger<SerilogTests>();
            ClassicAssert.IsNotNull(log);
            ClassicAssert.IsInstanceOf<SerilogLogger>(log);

            // Can we call level checkers with no exceptions? Serilog's default minimum level is Information.
            ClassicAssert.IsFalse(log.IsTraceEnabled);
            ClassicAssert.IsFalse(log.IsDebugEnabled);
            ClassicAssert.IsTrue(log.IsInfoEnabled);
            ClassicAssert.IsTrue(log.IsWarnEnabled);
            ClassicAssert.IsTrue(log.IsErrorEnabled);
            ClassicAssert.IsTrue(log.IsFatalEnabled);
        }
    }
}