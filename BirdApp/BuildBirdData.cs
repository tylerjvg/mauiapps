using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BirdAppMaui
{
    internal class BuildBirdData
    {
        public List<Bird> Birds;

        public BuildBirdData()
        {
            Birds = new List<Bird>();
            Birds.Add(new Bird
            {
                Name = "Blue Bird",
                Location = "North America",
                Details = "The blue bird is blue",
                ImageUrl = "bluebird.jpg"
            });

            Birds.Add(new Bird
            {
                Name = "Cardinal",
                Location = "North America",
                Details = "the cardinal is a red bird",
                ImageUrl = "cardinal.jpg"
            });

            Birds.Add(new Bird
            {
                Name = "Parrot",
                Location = "Tropical Places",
                Details = "Very colorful",
                ImageUrl = "parrot.jpg"
            });

            Birds.Add(new Bird
            {
                Name = "Bald Eagle",
                Location = "North America",
                Details = "Little white head",
                ImageUrl = "baldeagle.jpg"
            });
        }
    }
}
