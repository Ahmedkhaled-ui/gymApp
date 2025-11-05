using gymManamentDAL.Data.Context;
using gymManamentDAL.Entites;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace gymManamentDAL.Data.seeding
{
    public static class DataSeeding
    {

        public static bool SeedData( GymDbContext dbContext)
        {
            try {

                if (!dbContext.Category.Any())
                {
                    var categories = LoadDataFromJson<Category>("categories.json");
                    dbContext.Category.AddRange(categories);
                }

                if (!dbContext.Plans.Any())
                {
                    var Plans = LoadDataFromJson<Plans>("plans.json");
                    dbContext.Plans.AddRange(Plans);
                }
                return dbContext.SaveChanges() > 0;

            }
            catch (Exception ex)
            {
               return false;
            }



        }


        #region HelperMetod
        private static List<T> LoadDataFromJson<T>(string fileName)
        {

            var FilePath= Path.Combine(Directory.GetCurrentDirectory(),"wwwroot" , "Files", fileName);

            if (!File.Exists(FilePath))
                throw new FileNotFoundException();


            var jsonData = File.ReadAllText(FilePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };


            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(jsonData, options) ?? new List<T>();

        }



        private static List<T> data<T>(string fileName) { 
        

            var FilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files", fileName);

            if (File.Exists(FilePath))
            {
                throw new FileNotFoundException();

            } 
            var jsonData = File.ReadAllText(FilePath);

            var options = new JsonSerializerOptions
            {

                PropertyNameCaseInsensitive = true
            }; 

            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(jsonData , options)?? new List<T>();



        }
        #endregion
    }
}
