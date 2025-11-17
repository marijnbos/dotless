using System;

namespace dotless.Core.configuration
{
    public class WebConfigConfigurationLoader
    {
        internal static IConfigurationManager _configurationManager;

        public static IConfigurationManager ConfigurationManager
        {
            get => _configurationManager ?? (_configurationManager = new ConfigurationManagerWrapper());
            set
            {
                if (value == null) throw new ArgumentNullException("value");
                _configurationManager = value;
            }
        }

        public DotlessConfiguration GetConfiguration()
        {
            var webconfig = ConfigurationManager.GetSection<DotlessConfiguration>("dotless");

            if (webconfig == null)
                return DotlessConfiguration.GetDefaultWeb();

            webconfig.Web = true;

            return webconfig;
        }
    }
}
