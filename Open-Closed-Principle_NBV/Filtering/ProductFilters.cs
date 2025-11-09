using Open_Closed_Principle_NBV.Models;
using System;
using System.Collections.Generic;

namespace Open_Closed_Principle_NBV.Filtering
{
    public class ProductFilters
    {
        // we introduce two new interfaces that are open for extension
        public interface ISpecification<T>
        {
            bool IsSatisfied(T p);
        }

        public interface IFilter<T>
        {
            IEnumerable<T> Filter(IEnumerable<T> items, ISpecification<T> spec);
        }

        public class ColorSpecification : ISpecification<Product>
        {
            private readonly Color color;

            public ColorSpecification(Color color)
            {
                this.color = color;
            }

            public bool IsSatisfied(Product p)
            {
                return p.Color == color;
            }
        }

        public class SizeSpecification : ISpecification<Product>
        {
            private readonly Size size;

            public SizeSpecification(Size size)
            {
                this.size = size;
            }

            public bool IsSatisfied(Product p)
            {
                return p.Size == size;
            }
        }

        // combinator
        public class AndSpecification<T> : ISpecification<T>
        {
            private readonly ISpecification<T> first, second;

            public AndSpecification(ISpecification<T> first, ISpecification<T> second)
            {
                this.first = first ?? throw new ArgumentNullException(nameof(first));
                this.second = second ?? throw new ArgumentNullException(nameof(second));
            }

            public bool IsSatisfied(T p)
            {
                // Note: In your original code, this was hardcoded to Product.
                // This version is more generic.
                return first.IsSatisfied(p) && second.IsSatisfied(p);
            }
        }

        public class BetterFilter : IFilter<Product>
        {
            public IEnumerable<Product> Filter(IEnumerable<Product> items, ISpecification<Product> spec)
            {
                foreach (var i in items)
                    if (spec.IsSatisfied(i))
                        yield return i;
            }
        }
    }
}
