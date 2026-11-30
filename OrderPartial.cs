using System.Collections.Generic;

namespace UP02_Prokofev
{
    public partial class Order
    {
        /// <summary>
        /// Состав заказа строкой
        /// </summary>
        public string ArticleText
        {
            get
            {
                List<string> parts = new List<string>();
                foreach (OrderProduct item in OrderProduct)
                    parts.Add(item.Product.Article + ", " + item.Quantity);
                return string.Join(", ", parts);
            }
        }
    }
}
