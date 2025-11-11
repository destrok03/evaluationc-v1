namespace MonProjet.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string? Libelle { get; set; }
        public decimal Prix { get; set; }
        public int QteEnStock { get; set; }
        public Category? Categorie { get; set; }

        public decimal MontantEnStock => Prix * QteEnStock;
    }
}
