using System.ComponentModel;
namespace AutoTFF
{
    public class Config
    {
        [Description("Turn the plugin on or off")]
        public bool IsEnabled { get; set; } = true;
    }
}