using System.Collections.Generic;

namespace DataTransferApp.ViewModels
{
    public class HomeViewModel
    {
        public List<Models.CountryInfo> Countries { get; set; }
        public List<string> Games { get; set; }
        public List<string> Categories { get; set; }
        public string SelectedGame { get; set; }
        public string SelectedCategory { get; set; }
    }
}
