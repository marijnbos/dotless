using System;
using System.Globalization;

namespace dotless.Core.Plugins
{
    public class PluginParameter : IPluginParameter
    {
        public PluginParameter(string name, Type type, bool isMandatory)
        {
            Name = name;
            IsMandatory = isMandatory;
            Type = type;
        }

        private Type Type { get; }

        public string Name { get; }

        public bool IsMandatory { get; }

        public object Value { get; private set; }

        public string TypeDescription
        {
            get => Type.Name;
        }

        public void SetValue(string stringValue)
        {
            if (Type.Equals(typeof(bool)))
            {
                if (stringValue.Equals("true", StringComparison.InvariantCultureIgnoreCase) ||
                    stringValue.Equals("t", StringComparison.InvariantCultureIgnoreCase) ||
                    stringValue.Equals("1", StringComparison.InvariantCultureIgnoreCase))
                    Value = true;
                else
                    Value = false;
            }
            else
            {
                Value = Convert.ChangeType(stringValue, Type, CultureInfo.InvariantCulture);
            }
        }
    }
}
