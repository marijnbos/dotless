using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using dotless.Core.Importers;
using dotless.Core.Parser.Functions;
using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Parser.Tree;
using dotless.Core.Plugins;
using NUnit.Framework;

namespace dotless.Core.Test.Plugins
{
    [DisplayName("Plugin A")]
    [System.ComponentModel.Description("Plugs into A")]
    public class TestPlugin1 : IFunctionPlugin
    {
        public Dictionary<string, Type> GetFunctions()
        {
            return new Dictionary<string, Type> { { "test", typeof(TestFunction) } };
        }
    }

    public class TestFunction : Function
    {
        protected override Node Evaluate(Env env)
        {
            return new Quoted("test", true);
        }
    }

    [DisplayName("Plugin B")]
    [System.ComponentModel.Description("Plugs into B")]
    public class TestPlugin2 : IFunctionPlugin
    {
        public TestPlugin2()
        {
        }

        public TestPlugin2(string one, int two, decimal three, bool four, double five)
        {
            One = one;
            Two = two;
            Three = three;
            Four = four;
            Five = five;
        }

        public string One { get; set; }
        public int Two { get; set; }
        public decimal Three { get; set; }
        public bool Four { get; set; }
        public double Five { get; set; }

        public Dictionary<string, Type> GetFunctions()
        {
            return new Dictionary<string, Type>();
        }
    }

    public class TestPluginConfiguratorB : GenericPluginConfigurator<TestPlugin2>
    {
    }

    public abstract class PassThroughPlugin : VisitorPlugin
    {
        public PassThroughPlugin()
        {
            Nodes = new Dictionary<string, int>();
        }

        public Dictionary<string, int> Nodes { get; }

        public override Node Execute(Node node, out bool visitDeeper)
        {
            Assert.That(node, Is.Not.Null, "We should not try to visit null nodes");

            var nodeType = node.GetType().ToString();

            if (Nodes.ContainsKey(nodeType))
                Nodes[nodeType]++;
            else
                Nodes[nodeType] = 1;

            visitDeeper = true;
            return node;
        }
    }

    public class PassThroughAfterPlugin : PassThroughPlugin
    {
        public override VisitorPluginType AppliesTo
        {
            get => VisitorPluginType.AfterEvaluation;
        }
    }

    public class PassThroughBeforePlugin : PassThroughPlugin
    {
        public override VisitorPluginType AppliesTo
        {
            get => VisitorPluginType.BeforeEvaluation;
        }
    }

    public class PluginFixture : SpecFixtureBase
    {
        private static Parser.Parser GetParser()
        {
            var imports = new Dictionary<string, string>();

            imports["file.less"] = @"
.foo {
  color: red;
}
";
            return new Parser.Parser { Importer = new Importer(new DictionaryReader(imports)) };
        }

        [Test]
        public void TestLoadingAndConfigurating()
        {
            var plugins = PluginFinder.GetConfigurators(Assembly.GetAssembly(typeof(PluginFixture)));

            Assert.That(plugins.Count(), Is.EqualTo(4));

            var plugin1 = plugins.ElementAt(0);
            var plugin2 = plugins.ElementAt(1);
            var plugin3 = plugins.ElementAt(2);
            var plugin4 = plugins.ElementAt(3);

            Assert.That(plugin1, Is.InstanceOf<GenericPluginConfigurator<TestPlugin1>>());
            Assert.That(plugin2, Is.InstanceOf<GenericPluginConfigurator<PassThroughAfterPlugin>>());
            Assert.That(plugin3, Is.InstanceOf<GenericPluginConfigurator<PassThroughBeforePlugin>>());
            Assert.That(plugin4, Is.InstanceOf<TestPluginConfiguratorB>());

            Assert.That(plugin1.Name, Is.EqualTo("Plugin A"));
            Assert.That(plugin4.Name, Is.EqualTo("Plugin B"));
            Assert.That(plugin1.Description, Is.EqualTo("Plugs into A"));
            Assert.That(plugin4.Description, Is.EqualTo("Plugs into B"));
        }

        [Test]
        public void TestGenericConfiguratorParams1()
        {
            IPluginConfigurator plugin1 = new GenericPluginConfigurator<TestPlugin1>();
            Assert.That(plugin1.GetParameters().Count(), Is.EqualTo(0));
            plugin1.SetParameterValues(plugin1.GetParameters());
            Assert.That(plugin1.CreatePlugin(), Is.InstanceOf<TestPlugin1>());
        }

        [Test]
        public void TestGenericConfiguratorParams2()
        {
            IPluginConfigurator plugin2 = new GenericPluginConfigurator<TestPlugin2>();
            var parameters = plugin2.GetParameters();
            Assert.That(parameters.Count(), Is.EqualTo(5));
            //string one, int two, decimal three, bool four, double five
            TestParam(parameters.ElementAt(0), "one", "String", false);
            TestParam(parameters.ElementAt(1), "two", "Int32", false);
            TestParam(parameters.ElementAt(2), "three", "Decimal", false);
            TestParam(parameters.ElementAt(3), "four", "Boolean", false);
            TestParam(parameters.ElementAt(4), "five", "Double", false);
            plugin2.SetParameterValues(null);
            Assert.That(plugin2.CreatePlugin(), Is.InstanceOf<TestPlugin2>());
        }

        private void TestParam(IPluginParameter param, string name, string typeDescription, bool isMandatory)
        {
            Assert.That(param.Name, Is.EqualTo(name));
            Assert.That(param.TypeDescription, Is.EqualTo(typeDescription));
            Assert.That(param.IsMandatory, Is.EqualTo(isMandatory));
        }

        [Test]
        public void TestGenericConfiguratorParams3()
        {
            IPluginConfigurator plugin2 = new GenericPluginConfigurator<TestPlugin2>();
            var parameters = plugin2.GetParameters();
            //string one, int two, decimal three, bool four, double five
            parameters.ElementAt(0).SetValue("string");
            parameters.ElementAt(1).SetValue("2");
            parameters.ElementAt(2).SetValue("3.45");
            parameters.ElementAt(3).SetValue("true");
            parameters.ElementAt(4).SetValue("4.567");
            plugin2.SetParameterValues(parameters);
            Assert.That(plugin2.CreatePlugin(), Is.InstanceOf<TestPlugin2>());

            var plugin = plugin2.CreatePlugin() as TestPlugin2;
            Assert.That(plugin.One, Is.EqualTo("string"));
            Assert.That(plugin.Two, Is.EqualTo(2));
            Assert.That(plugin.Three, Is.EqualTo(3.45m));
            Assert.That(plugin.Four, Is.EqualTo(true));
            Assert.That(plugin.Five, Is.EqualTo(4.567d));
        }

        [Test]
        public void CanNavigateThrough()
        {
            var input = @"
.cl(@a) {
  prop: alpha(opacity=56);
  propb: bar(45px);
  propc: progid:Blah.Blah(blah=78);
  propd: @a;
}

@b: 4;

.clb:nth-of-type(@b) {
 .cl(89px);
 prope: red;
 // comment 1
 &:hover {
   /* comment 2*/
   propf: red #fd0,keyword;
   propg: (8 + 4) / 2;
 }
}
@-webkit-keyframes fontbulger {
  0% {
    font-size: 10px;
  }
  30.5% {
    font-size: 15px;
  }
  100% {
    font-size: 12px;
  }
}
#box {
  -webkit-animation: fontbulger 2s infinite;
}
@import ""file.less"";
.notCalled(@d) {
  proph: red;
}
";
            var expected = @"
.clb:nth-of-type(4) {
  prop: alpha(opacity=56);
  propb: bar(45px);
  propc: progid:Blah.Blah(blah=78);
  propd: 89px;
  prope: red;
}
.clb:nth-of-type(4):hover {
  /* comment 2*/
  propf: red #fd0, keyword;
  propg: 6;
}
@-webkit-keyframes fontbulger {
  0% {
    font-size: 10px;
  }
  30.5% {
    font-size: 15px;
  }
  100% {
    font-size: 12px;
  }
}
#box {
  -webkit-animation: fontbulger 2s infinite;
}
.foo {
  color: red;
}
";
            AssertLess(input, expected, GetParser());

            // TODO: Investigate these numbers
            Assert.That(PassThroughBeforePlugin.Nodes[typeof(Rule).ToString()], Is.EqualTo(16));
            Assert.That(PassThroughAfterPlugin.Nodes[typeof(Rule).ToString()], Is.EqualTo(20));

            // Some rules are preference parsed into quoted text rather than expressions and values
            Assert.That(PassThroughBeforePlugin.Nodes[typeof(Color).ToString()], Is.EqualTo(1));
            Assert.That(PassThroughAfterPlugin.Nodes[typeof(Color).ToString()], Is.EqualTo(4));

            Assert.That(PassThroughBeforePlugin.Nodes[typeof(Number).ToString()], Is.EqualTo(11));
            Assert.That(PassThroughAfterPlugin.Nodes[typeof(Number).ToString()], Is.EqualTo(9));
        }
    }
}
