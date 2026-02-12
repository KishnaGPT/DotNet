namespace WebAPIModelBind.Models.Repositories
{
    public static class ShirtRepository
    {
        private static List<Shirt> shirts = new List<Shirt>()
        {
            new Shirt{ Id = 1, Brand = "Nike", Color = "Red", size = 40, Gender ="Men", Price = 500},
            new Shirt{ Id = 2, Brand = "Adidas", Color ="Blue", size = 38, Gender ="Women", Price = 450 },
            new Shirt{ Id = 3, Brand = "Puma", Color = "Green", size = 42, Gender="Men", Price = 550 },
            new Shirt{ Id = 4,  Brand = "Reebok", Color = "Black", size = 36, Gender ="Women", Price = 400 }
        };

        public static bool ShirtExists(int id)
        {
            return shirts.Any(x => x.Id == id);
        }

        public static Shirt? GetShirtById(int id)
        {
            return shirts.FirstOrDefault(x => x.Id == id);
        }
    }
}
