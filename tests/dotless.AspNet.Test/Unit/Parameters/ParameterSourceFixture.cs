using System.Net;
using dotless.Core.configuration;
using dotless.Core.Parameters;
using dotless.TestFixtures;
using NUnit.Framework;

namespace dotless.Test.Unit.Parameters
{
    public class ParameterSourceFixture : HttpFixtureBase
    {
        [Test]
        public void ReturnsEmptyDictionaryIfNoParametersArePassed()
        {
            var queryStringParameterSource = new QueryStringParameterSource(Http.Object);

            var dictionary = queryStringParameterSource.GetParameters();

            Assert.That(dictionary.Count, Is.EqualTo(0));
        }

        [Test]
        public void GetsParametersFromQueryStringDictionary()
        {
            var queryStringParameterSource = new QueryStringParameterSource(Http.Object);
            QueryString["hello"] = "world";

            var dictionary = queryStringParameterSource.GetParameters();

            Assert.That(dictionary["hello"], Is.Not.Null);
        }

        [Test]
        public void CanHandleMultipleEntries()
        {
            var queryStringParameterSource = new QueryStringParameterSource(Http.Object);

            QueryString["hello"] = "world";
            QueryString["something"] = "else";
            QueryString["width"] = "15px";

            var dictionary = queryStringParameterSource.GetParameters();

            Assert.That(dictionary.Count, Is.EqualTo(3));
        }

        [Test]
        public void CanHandleNullEntries()
        {
            var queryStringParameterSource = new QueryStringParameterSource(Http.Object);

            QueryString["hello"] = "world";
            QueryString[null] = "1234567890";
            QueryString["width"] = "15px";

            var dictionary = queryStringParameterSource.GetParameters();

            Assert.That(dictionary.Count, Is.EqualTo(2));
        }

        [Test]
        public void AttackOnKey()
        {
            var queryStringParameterSource = new QueryStringParameterSource(Http.Object);

            QueryString["a:1;c:expression(alert(1));b"] = "world";

            var dictionary = queryStringParameterSource.GetParameters();

            Assert.That(dictionary.Count, Is.EqualTo(0));
        }

        [Test]
        public void AttackOnValue()
        {
            var queryStringParameterSource = new QueryStringParameterSource(WebRequestMethods.Http.Object);

            QueryString["a"] = "world;b:expression(alert(2));c";

            var dictionary = queryStringParameterSource.GetParameters();

            Assert.That(dictionary.Count, Is.EqualTo(0));
        }

        [Test]
        public void TestValidKeysAccepted()
        {
            var queryStringParameterSource = new QueryStringParameterSource(WebRequestMethods.Http.Object);

            QueryString["a-b_--oilAB9_01"] = "world";

            var dictionary = queryStringParameterSource.GetParameters();

            Assert.That(dictionary.Count, Is.EqualTo(1));
        }

        [Test]
        public void TestValidValuesAccepted()
        {
            var queryStringParameterSource = new QueryStringParameterSource(Http.Object);

            QueryString["key1"] = "#fff";
            QueryString["key2"] = "#fff000";
            QueryString["key3"] = "red";
            QueryString["key4"] = "@var-_1";
            QueryString["key5"] = "1.2px";
            QueryString["key6"] = "left";
            QueryString["key7"] = "var, blah";

            var dictionary = queryStringParameterSource.GetParameters();

            Assert.That(dictionary.Count, Is.EqualTo(7));
        }

        [Test]
        public void ShouldSkipSessionParam()
        {
            const string paramName = "loadSession";

            Config.SessionMode = DotlessSessionStateMode.QueryParam;
            Config.SessionQueryParamName = paramName;

            var queryStringParameterSource = new QueryStringParameterSource(Http.Object);

            QueryString[paramName] = "yeah";

            var dictionary = queryStringParameterSource.GetParameters();

            Assert.That(dictionary.ContainsKey(paramName, Is.EqualTo(false)));
        }
    }
}
