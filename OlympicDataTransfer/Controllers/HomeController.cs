using DataTransferApp.Models;
using DataTransferApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace DataTransferApp.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index(string game = "ALL", string category = "ALL")
        {
            List<CountryInfo> allData = GetMockData();

            IEnumerable<CountryInfo> filteredData = allData;

            //filter by game
            if (game != "ALL" && !string.IsNullOrEmpty(game))
            {
                filteredData = filteredData.Where(c => c.Game == game);
            }

            //filter by category
            if (category != "ALL" && !string.IsNullOrEmpty(category))
            {
                filteredData = filteredData.Where(c => c.Category == category);
            }

            //sort alphabetically
            List<CountryInfo> finalCountries = filteredData.OrderBy(c => c.Name).ToList();

            //build the ViewModel
            HomeViewModel model = new HomeViewModel();
            model.Countries = finalCountries;

            //set up our left side link options
            model.Games = new List<string> { "ALL", "Winter Olympics", "Summer Olympics", "Paralympics", "Youth Olympic Games" };
            model.Categories = new List<string> { "ALL", "Indoor", "Outdoor" };

            //remember what is currently selected
            model.SelectedGame = game;
            model.SelectedCategory = category;

            return View(model);
        }

        private List<CountryInfo> GetMockData()
        {
            List<CountryInfo> data = new List<CountryInfo>
            {
                new CountryInfo { Name = "Austria", Game = "Paralympics", Sport = "Canoe Sprint", Category = "Outdoor", FlagUrl = "https://flagcdn.com/at.svg" },
                new CountryInfo { Name = "Brazil", Game = "Summer Olympics", Sport = "Road Cycling", Category = "Outdoor", FlagUrl = "https://flagcdn.com/br.svg" },
                new CountryInfo { Name = "Canada", Game = "Winter Olympics", Sport = "Curling", Category = "Indoor", FlagUrl = "https://flagcdn.com/ca.svg" },
                new CountryInfo { Name = "China", Game = "Summer Olympics", Sport = "Diving", Category = "Indoor", FlagUrl = "https://flagcdn.com/cn.svg" },
                new CountryInfo { Name = "Cyprus", Game = "Youth Olympic Games", Sport = "Breakdancing", Category = "Indoor", FlagUrl = "https://flagcdn.com/cy.svg" },
                new CountryInfo { Name = "Finland", Game = "Youth Olympic Games", Sport = "Skateboarding", Category = "Outdoor", FlagUrl = "https://flagcdn.com/fi.svg" },
                new CountryInfo { Name = "France", Game = "Youth Olympic Games", Sport = "Breakdancing", Category = "Indoor", FlagUrl = "https://flagcdn.com/fr.svg" },
                new CountryInfo { Name = "Germany", Game = "Summer Olympics", Sport = "Diving", Category = "Indoor", FlagUrl = "https://flagcdn.com/de.svg" },
                new CountryInfo { Name = "Great Britain", Game = "Winter Olympics", Sport = "Curling", Category = "Indoor", FlagUrl = "https://flagcdn.com/gb.svg" },
                new CountryInfo { Name = "Italy", Game = "Winter Olympics", Sport = "Bobsleigh", Category = "Outdoor", FlagUrl = "https://flagcdn.com/it.svg" },
                new CountryInfo { Name = "Jamaica", Game = "Winter Olympics", Sport = "Bobsleigh", Category = "Outdoor", FlagUrl = "https://flagcdn.com/jm.svg" },
                new CountryInfo { Name = "Japan", Game = "Winter Olympics", Sport = "Bobsleigh", Category = "Outdoor", FlagUrl = "https://flagcdn.com/jp.svg" },
                new CountryInfo { Name = "Mexico", Game = "Summer Olympics", Sport = "Diving", Category = "Indoor", FlagUrl = "https://flagcdn.com/mx.svg" },
                new CountryInfo { Name = "Netherlands", Game = "Summer Olympics", Sport = "Cycling", Category = "Outdoor", FlagUrl = "https://flagcdn.com/nl.svg" },
                new CountryInfo { Name = "Pakistan", Game = "Paralympics", Sport = "Canoe Sprint", Category = "Outdoor", FlagUrl = "https://flagcdn.com/pk.svg" },
                new CountryInfo { Name = "Portugal", Game = "Youth Olympic Games", Sport = "Skateboarding", Category = "Outdoor", FlagUrl = "https://flagcdn.com/pt.svg" },
                new CountryInfo { Name = "Russia", Game = "Youth Olympic Games", Sport = "Breakdancing", Category = "Indoor", FlagUrl = "https://flagcdn.com/ru.svg" },
                new CountryInfo { Name = "Slovakia", Game = "Youth Olympic Games", Sport = "Skateboarding", Category = "Outdoor", FlagUrl = "https://flagcdn.com/sk.svg" },
                new CountryInfo { Name = "Sweden", Game = "Winter Olympics", Sport = "Curling", Category = "Indoor", FlagUrl = "https://flagcdn.com/se.svg" },
                new CountryInfo { Name = "Thailand", Game = "Paralympics", Sport = "Archery", Category = "Indoor", FlagUrl = "https://flagcdn.com/th.svg" },
                new CountryInfo { Name = "Ukraine", Game = "Paralympics", Sport = "Archery", Category = "Indoor", FlagUrl = "https://flagcdn.com/ua.svg" },
                new CountryInfo { Name = "Uruguay", Game = "Paralympics", Sport = "Archery", Category = "Indoor", FlagUrl = "https://flagcdn.com/uy.svg" },
                new CountryInfo { Name = "USA", Game = "Summer Olympics", Sport = "Road Cycling", Category = "Outdoor", FlagUrl = "https://flagcdn.com/us.svg" },
                new CountryInfo { Name = "Zimbabwe", Game = "Paralympics", Sport = "Canoe Sprint", Category = "Outdoor", FlagUrl = "https://flagcdn.com/zw.svg" }
            };
            return data;
        }
    }
}
