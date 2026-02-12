namespace WebAPIModelBind.Models.Repositories
{
    public static class ShirtRepository
    {
        private static List<Shirt> shirts = new List<Shirt>()
        {
            new Shirt{ Id = 1, Brand = "Nike", Color = "Red", Size = 40, Gender ="Men", Price = 500},
            new Shirt{ Id = 2, Brand = "Adidas", Color ="Blue", Size = 38, Gender ="Women", Price = 450 },
            new Shirt{ Id = 3, Brand = "Puma", Color = "Green", Size = 42, Gender="Men", Price = 550 },
            new Shirt{ Id = 4,  Brand = "Reebok", Color = "Black",Size = 36, Gender ="Women", Price = 400 }
        };

        public static bool ShirtExists(int id)
        {
            return shirts.Any(x => x.Id == id);
        }

        public static List<Shirt> GetShirts()
        {
            return shirts;
        }

        public static Shirt? GetShirtById(int id)
        {
            return shirts.FirstOrDefault(x => x.Id == id);
        }
        //to check the shirt by its property whether it is exist or not
        public static Shirt? GetShirtByProperty(string? brand, string? gender, string? color, int? size)
        {
            return shirts.FirstOrDefault(x =>
                !string.IsNullOrWhiteSpace(brand) && !string.IsNullOrWhiteSpace(x.Brand) && x.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase)
                &&
                !string.IsNullOrWhiteSpace(gender) && !string.IsNullOrWhiteSpace(x.Gender) && x.Gender.Equals(gender, StringComparison.OrdinalIgnoreCase)
                &&
                !string.IsNullOrWhiteSpace(color) && !string.IsNullOrWhiteSpace (x.Color) && x.Color.Equals(color, StringComparison.OrdinalIgnoreCase)
                &&
                size.HasValue && x.Size.HasValue && size.Value == x.Size.Value
            );
        }

        public static void AddShirt(Shirt shirt)
        {
            int maxId = shirts.Max(x => x.Id); //it will return the maxmimum id from the shirt list
            shirt.Id = maxId + 1; //it will add 1 to the maximum id and assign it to the new shirt
            shirts.Add(shirt); //it will add the new shirt to the shirt list
        }

        public static void UpdateShirt(Shirt shirt)
        {
            var shirtToUpdate = shirts.First(x => x.Id == shirt.Id); //it will find the shirt to update by its id
            shirtToUpdate.Brand = shirt.Brand;
            shirtToUpdate.Color = shirt.Color;
            shirtToUpdate.Size = shirt.Size;
            shirtToUpdate.Gender = shirt.Gender;
            shirtToUpdate.Price = shirt.Price;

        }

        public static void DeleteShirt(int id)
        {
            var shirt = GetShirtById(id);
            if(shirt != null)
            {
                shirts.Remove(shirt);
            }
        }
    }
}
