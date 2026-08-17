using Microsoft.VisualStudio.TestTools.UnitTesting;
using NPA.CSD.Repositories;
using System;

namespace NPA.SSIS.Tests.StatistcTests
{
    [TestClass]
    public class OutputTests
    {
        [TestMethod]
        public void ToString()
        {
            var stats = new RepoStatistics("supplier");

            var result = stats.ToString();

            Assert.IsTrue(!result.Contains("object"));
        }
    }
}
