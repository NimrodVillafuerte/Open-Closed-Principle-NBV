namespace Open_Closed_Principle_NBV.Models
{
    public class Product
    {
        public string Name { get; set; }
        public Color Color { get; set; }
        public Size Size { get; set; }

        // This is the new parameterless constructor that the model binder needs.
        public Product()
        {
            // You can leave this empty. The properties will be set by the model binder.
            // Or you can set default values if you want. For example:
            // Name = "New Product"; 
        }

        // This is your existing constructor. It's good to keep it for other uses.
        public Product(string name, Color color, Size size)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Color = color;
            Size = size;
        }
    }

    public enum Color
    {
        Red, Green, Blue, Black, White, Yellow, Pink, Purple
    }

    public enum Size
    {
        Small, Medium, Large, Huge
    }

    //SpecificationInterface (ISpecification)

    //ColorSpecification : ISpecification

    //SizeSpecification : ISpecification

    //AndSpecification : ISpecification

    //FilterInterface (IFilter)

    //BetterFilter : IFilter
}

