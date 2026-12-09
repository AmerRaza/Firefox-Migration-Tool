using System;

namespace BrowserMigrationTool.CLI.Models
{
    public class DataTypeViewModel
    {
        public string Name { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public bool IsSelected { get; set; }
        public string Description { get; set; } = "";
        public int ItemCount { get; set; }
        public bool IsAvailable { get; set; } = true;
    }
}