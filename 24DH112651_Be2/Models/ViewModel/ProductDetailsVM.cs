using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PagedList;
namespace _24DH112651_Be2.Models.ViewModel
{
    public class ProductDetailsVM
    {
        public Product Product { get; set; }

        // 2. Số lượng người dùng muốn mua
        public int quantity { get; set; } = 1; // Mặc định là 1

        // 3. Tính giá trị tạm tính (Slide 16 có, nhưng bị comment đi)
        // public decimal estimatedValue { get; set; }

        // 4. Các thuộc tính phân trang cho TopProducts
        public int PageNumber { get; set; } = 1; // Trang hiện tại
        public int PageSize { get; set; } = 3; // Số sản phẩm mỗi trang (slide 16 ghi 3)

        // 5. Danh sách 8 sản phẩm cùng danh mục (Sản phẩm tương tự)
        public PagedList.IPagedList<Product> RelatedProducts { get; set; }

        // 6. Danh sách 8 sản phẩm bán chạy nhất cùng danh mục (Top Deals)
        public PagedList.IPagedList<Product> TopProducts { get; set; }
    }
}