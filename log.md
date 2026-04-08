## CÁC CÔNG VIỆC CẦN LÀM:
-Thiết kế Layout cho ứng dụng Admin
-Sử dụng AdminLTE4 ,Bootrap5
-Thay đổi file _Layout .cshtml
## Các Controller và Action dự kiến (chức năng dự kiến):

## Home 
-	Home/Index
-	Home/About
## Account
-	Account/Login
-	Account/Logout
-	Account/ChangePassword
## Supplier
-	Supplier/Index
	- Hiển thị danh sách nhà cung cấp dưới dạng phân trang
	- Tìm kiếm nhà cung cấp
	- Điều hướng đến các chức năng khác của nhà cung cấp
-	Supplier/Create
-	Supplier/Edit/{id}
-	Supplier/Delete/{id}
## Customer
-	Customer/Index
-	Customer/Create
-	Customer/Edit/{id}
-	Customer/Delete/{id}
-	Customer/ChangePassword
## Shipper
-	Shipper/Index
-	Shipper/Create
-	Shipper/Edit/{id}
-	Shipper/Delete/{id}
## Employee
-	Employee/Index
-	Employee/Create
-	Employee/Edit/{id}
-	Employee/Delete/{id}
-	Employee/ChangePassword/{id}
-	Employee/ChangeRole/{id}
## Category
-	Category/Index
-	Category/Create
-	Category/Edit/{id}
-	Category/Delete/{id}
##  Product
-	Product/Index
-	Product/Detail/{id}
-	Product/Create
-	Product/Edit/{id}
-	Product/Delete/{id}
-	Product/ListAttribute/{id}
-	Product/CreateAttribute/{id}
-	Product/EditAttribute/{id}?attributeId= { attributeId}
-	Product/DeleteAttribute/{id}?attributeId= { attributeId}
-	Product/ListPhotos/{id}
-	Product/CreatePhotos/{id}
-	Product/EditPhotos/{id}?photoId= { photoId}
-	Product/DeletePhotos/{id}?photoId= { photoId}
## Order
- Order/Index
- Order/Create
- Order/Search
- Order/Create
- Order/Detail/{id}
- Order/EditCartItem/{id}?productId={productId}
- Order/DeleteCartItem/{id}?productId={productId}
- Order/ClearCart
- Order/Accept/{id}
- Order/Shipping/{id}
- Order/Finish/{id}
- Order/Reject/{id}
- Order/Cancel/{id}
- Order/Delete/{id}
- CTRL+RR để đổi tên tất cả các tên cso trong solution

- Các đối tượng supplier customer shipper emloyee category cần các phép xử lí dữ liệu tương tự nhau(CRUD) đơn giản :
- Tìm kiếm lấy dữ liệu dưới dạn phân trang
- Truy vấn dữ liệu của 1 bản ghi
- Insert được một bản ghi vào bảng
- Update được một bản ghi vào bảng
- Delete một bản ghi từ bảng
- Kiểm tra xem 1 bản ghi có dữ liệu liên quan hay không ?
---------Tạo interface định nghĩa các phép xử lí dữ liệu cần cài đặt trên các dối tượng này.
---------interface IgenericRepository
- co sở được cài đặt bởi các lệnh sau :
- -- 1. Bảng Provinces: Lưu danh sách các tỉnh/thành phố
CREATE TABLE [dbo].[Provinces]
(
	[ProvinceName] [nvarchar](255) NOT NULL PRIMARY KEY
) 
GO
-- 2. Bảng Suppliers: Lưu danh sách nhà cung cấp
CREATE TABLE [dbo].[Suppliers]
(
	[SupplierID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[SupplierName] [nvarchar](255) NOT NULL,
	[ContactName] [nvarchar](255) NOT NULL,
	[Province] [nvarchar](255) NULL,
	[Address] [nvarchar](255) NULL,
	[Phone] [nvarchar](255) NULL,
	[Email] [nvarchar](255) NULL
)
GO
-- 3. Bảng Customers: Lưu danh sách khách hàng
CREATE TABLE [dbo].[Customers]
(
	[CustomerID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[CustomerName] [nvarchar](255) NOT NULL,
	[ContactName] [nvarchar](255) NOT NULL,
	[Province] [nvarchar](255) NULL,
	[Address] [nvarchar](255) NULL,
	[Phone] [nvarchar](255) NULL,
	[Email] [nvarchar](50) NULL,
	[Password] [nvarchar](50) NULL,
	[IsLocked] [bit] NULL
)
GO

-- 4. Bảng Employees: Lưu dữ liệu nhân viên
CREATE TABLE [dbo].[Employees]
(
	[EmployeeID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[FullName] [nvarchar](255) NOT NULL,
	[BirthDate] [date] NULL,
	[Address] [nvarchar](255) NULL,
	[Phone] [nvarchar](255) NULL,
	[Email] [nvarchar](50) NULL UNIQUE,
	[Password] [nvarchar](50) NULL,
	[Photo] [nvarchar](255) NULL,
	[IsWorking] [bit] NULL,
	[RoleNames] [nvarchar](500) NULL
)
GO

-- 5. Bảng Shippers: Lưu dữ liệu người giao hàng
CREATE TABLE [dbo].[Shippers]
(
	[ShipperID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[ShipperName] [nvarchar](255) NOT NULL,
	[Phone] [nvarchar](255) NULL
)
GO

-- 6. Bảng Categories: Lưu danh mục loại hàng
CREATE TABLE [dbo].[Categories]
(
	[CategoryID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[CategoryName] [nvarchar](255) NOT NULL,
	[Description] [nvarchar](255) NULL
)
GO

-- 7. Bảng Products: Lưu dữ liệu mặt hàng
CREATE TABLE [dbo].[Products]
(
	[ProductID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[ProductName] [nvarchar](255) NOT NULL,
	[ProductDescription] [nvarchar](2000) NULL,
	[SupplierID] [int] NULL,
	[CategoryID] [int] NULL,
	[Unit] [nvarchar](255) NOT NULL,
	[Price] [money] NOT NULL,
	[Photo] [nvarchar](255) NULL,
	[IsSelling] [bit] NULL
)
GO

-- 8. Bảng ProductAttributes: Lưu danh sách các thuộc tính của mặt hàng
CREATE TABLE [dbo].[ProductAttributes]
(
	[AttributeID] [bigint] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[ProductID] [int] NOT NULL,
	[AttributeName] [nvarchar](255) NOT NULL,
	[AttributeValue] [nvarchar](500) NOT NULL,
	[DisplayOrder] [int] NOT NULL
)
GO

-- 9. Bảng ProductPhotos: Lưu danh sách ảnh của mặt hàng
CREATE TABLE [dbo].[ProductPhotos]
(
	[PhotoID] [bigint] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[ProductID] [int] NOT NULL,
	[Photo] [nvarchar](255) NOT NULL,
	[Description] [nvarchar](255) NOT NULL,
	[DisplayOrder] [int] NOT NULL,
	[IsHidden] [bit] NOT NULL
)
GO

-- 10. Bảng OrderStatus: Lưu dữ liệu định nghĩa các trạng thái của đơn hàng
CREATE TABLE [dbo].[OrderStatus]
(
	[Status] [int] NOT NULL PRIMARY KEY,
	[Description] [nvarchar](50) NOT NULL
)
GO

-- 11. Bảng Orders: Lưu dữ liệu đơn hangf
CREATE TABLE [dbo].[Orders]
(
	[OrderID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[CustomerID] [int] NULL,
	[OrderTime] [datetime] NOT NULL,
	[DeliveryProvince] [nvarchar](255) NULL,
	[DeliveryAddress] [nvarchar](255) NULL,
	[EmployeeID] [int] NULL,
	[AcceptTime] [datetime] NULL,
	[ShipperID] [int] NULL,
	[ShippedTime] [datetime] NULL,
	[FinishedTime] [datetime] NULL,
	[Status] [int] NOT NULL	
)
GO

-- 12. Bảng OrderDetails: Lưu thông tin chi tiết các mặt hàng được bán trong đơn hàng
CREATE TABLE [dbo].[OrderDetails]
(
	[OrderID] [int] NOT NULL,
	[ProductID] [int] NOT NULL,
	[Quantity] [int] NOT NULL,
	[SalePrice] [money] NOT NULL,
	PRIMARY KEY ([OrderID], [ProductID])
)
GO

-- Thiết lập mối quan hệ giữa các bảng
ALTER TABLE [dbo].[Suppliers]  
ADD FOREIGN KEY([Province])
	REFERENCES [dbo].[Provinces] ([ProvinceName])
GO

ALTER TABLE [dbo].[Customers]  
ADD	FOREIGN KEY([Province])
	REFERENCES [dbo].[Provinces] ([ProvinceName])
GO

ALTER TABLE [dbo].[Products]
ADD	FOREIGN KEY([CategoryID])
	REFERENCES [dbo].[Categories] ([CategoryID])
GO

ALTER TABLE [dbo].[Products]  
ADD	FOREIGN KEY([SupplierID])
	REFERENCES [dbo].[Suppliers] ([SupplierID])
GO

ALTER TABLE [dbo].[ProductAttributes] 
ADD	FOREIGN KEY([ProductID])
	REFERENCES [dbo].[Products] ([ProductID])
GO

ALTER TABLE [dbo].[ProductPhotos]
ADD	FOREIGN KEY([ProductID])
	REFERENCES [dbo].[Products] ([ProductID])
GO

ALTER TABLE [dbo].[Orders]  
ADD	FOREIGN KEY([CustomerID])
	REFERENCES [dbo].[Customers] ([CustomerID])
GO

ALTER TABLE [dbo].[Orders]  
ADD FOREIGN KEY([EmployeeID])
	REFERENCES [dbo].[Employees] ([EmployeeID])
GO

ALTER TABLE [dbo].[Orders]
ADD	FOREIGN KEY([ShipperID])
	REFERENCES [dbo].[Shippers] ([ShipperID])
GO

ALTER TABLE [dbo].[Orders]
ADD	FOREIGN KEY([Status])
	REFERENCES [dbo].[OrderStatus] ([Status])
GO

ALTER TABLE [dbo].[OrderDetails]  
ADD	FOREIGN KEY([OrderID])
	REFERENCES [dbo].[Orders] ([OrderID])
GO

ALTER TABLE [dbo].[OrderDetails]  
ADD FOREIGN KEY([ProductID])
	REFERENCES [dbo].[Products] ([ProductID])
GO


-- vIẾT LỚP SUPPLIER RESPONSITORY CÀI ĐẶTCHO INTERCFACEINGENẺICRESPONSITORY VỚI ENITYT LÀ SUPPLIER NHƯ SAU:
- namespace SV22T1020368.Models.Partner
{
    /// <summary>
    /// Nhà cung cấp
    /// </summary>
    public class Supplier
    {
        /// <summary>
        /// Mã nhà cung cấp
        /// </summary>
        public int SupplierID { get; set; }
        /// <summary>
        /// Tên nhà cung cấp
        /// </summary>
        public string SupplierName { get; set; } = string.Empty;
        /// <summary>
        /// Tên giao dịch
        /// </summary>
        public string ContactName { get; set; } = string.Empty;
        /// <summary>
        /// Tỉnh thành
        /// </summary>
        public string? Province { get; set; }
        /// <summary>
        /// Địa chỉ
        /// </summary>
        public string? Address { get; set; }
        /// <summary>
        /// Điện thoại
        /// </summary>
        public string? Phone { get; set; }
        /// <summary>
        /// Email
        /// </summary>
        public string? Email { get; set; }
    }
}
- có các cái sau :
- namespace SV22T1020368.Models.Common
{
    /// <summary>
    /// Lớp dùng để biểu diễn kết quả truy vấn/tìm kiếm dữ liệu dưới dạng phân trang
    /// </summary>
    /// <typeparam name="T">Kiểu của dữ liệu truy vấn được</typeparam>
    public class PagedResult<T> where T : class
    {
        /// <summary>
        /// Trang đang được hiển thị
        /// </summary>
        public int Page { get; set; }
        /// <summary>
        /// Số dòng được hiển thị trên mỗi trang (0 có nghĩa là hiển thị tất cả các dòng trên một trang/không phân trang)
        /// </summary>
        public int PageSize { get; set; }        
        /// <summary>
        /// Tổng số dòng dữ liệu được tìm thấy
        /// </summary>
        public int RowCount { get; set; }
        /// <summary>
        /// Danh sách các dòng dữ liệu được hiển thị trên trang hiện tại
        /// </summary>
        public List<T> DataItems { get; set; } = new List<T>();

        /// <summary>
        /// Tổng số trang
        /// </summary>
        public int PageCount
        {
            get
            {
                if (PageSize == 0)
                    return 1;
                return (int)Math.Ceiling((decimal)RowCount / PageSize);
            }
        }
        /// <summary>
        /// Có trang trước không?
        /// </summary>
        public bool HasPreviousPage => Page > 1;
        /// <summary>
        /// Có trang sau không?
        /// </summary>
        public bool HasNextPage => Page < PageCount;             
        /// <summary>
        /// Lấy danh sách các trang được hiển thị trên thanh phân trang
        /// </summary>
        /// <param name="n">Số lượng trang lân cận trang hiện tại cần được hiển thị</param>
        /// <returns></returns>
        public List<PageItem> GetDisplayPages(int n = 5)
        {
            var result = new List<PageItem>();

            if (PageCount == 0)
                return result;

            n = n > 0 ? n : 5; //Giá trị n không hợp lệ, đặt lại về mặc định            

            int currentPage = Page;
            if (currentPage < 1) 
                currentPage = 1;
            else if (currentPage > PageCount)
                currentPage = PageCount;

            int displayedPages = 2 * n + 1;     //Số lượng trang tối đa hiển thị trên thanh phân trang (bao gồm cả trang hiện tại)
            int startPage = currentPage - n;    //Trang bắt đầu hiển thị
            int endPage = currentPage + n;      //Trang kết thúc hiển thị

            //Nếu thiếu bên trái
            if (startPage < 1)
            {
                endPage += (1 - startPage);
                startPage = 1;
            }

            //Nếu thiếu bên phải
            if (endPage > PageCount)
            {
                startPage -= (endPage - PageCount);
                endPage = PageCount;
            }

            //Gán lại bằng 1 nếu startPage bị âm sau khi trừ
            if (startPage < 1)
                startPage = 1;

            //Đảm bảo không vượt quá displayedPages
            if (endPage - startPage + 1 > displayedPages)
                endPage = startPage + displayedPages - 1;

            //Trang đầu
            if (startPage > 1)
            {
                result.Add(new PageItem(1, currentPage == 1));
                //Thêm dấu "..." để phân cách nếu có nhiều trang ở giữa
                if (startPage > 2)
                    result.Add(new PageItem(0));
            }

            //Trang hiện tại và các trang lân cận
            for (int i = startPage; i <= endPage; i++)
            {
                result.Add(new PageItem(i, i == currentPage));
            }

            //Trang cuối
            if (endPage < PageCount)
            {
                //Thêm dấu "..." để phân cách nếu có nhiều trang ở giữa
                if (endPage < PageCount - 1)
                    result.Add(new PageItem(0));
                result.Add(new PageItem(PageCount, currentPage == PageCount));
            }

            return result;
        }
    }
}
namespace SV22T1020368.Models.Common
{
    /// <summary>
    /// Phần tử trên thanh phân trang, có thể là một số trang hoặc dấu "..." để phân cách các nhóm trang
    /// </summary>
    public class PageItem
    {
        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="pageNumber">0 nếu là phần tử dùng để thể hiện dấu "..." phân cách</param>
        /// <param name="isCurrent"></param>
        public PageItem(int pageNumber, bool isCurrent = false)
        {
            Page = pageNumber;
            IsCurrent = isCurrent;
        }
        /// <summary>
        /// Số trang (có giá trị là 0 nếu là dấu "..." để phân cách các nhóm trang)
        /// </summary>
        public int Page { get; set; }
        /// <summary>
        /// Có phải là trang hiện tại hay không?
        /// </summary>
        public bool IsCurrent { get; set; }
        /// <summary>
        /// Có phải là vị trí hiển thị dấu "..." để phân cách các nhóm trang hay không?
        /// </summary>
        public bool IsEllipsis => Page == 0;
    }
}
namespace SV22T1020368.Models.Common
{
    /// <summary>
    /// Lớp dùng để biểu diễn thông tin đầu vào của một truy vấn/tìm kiếm 
    /// dữ liệu đơn giản dưới dạng phân trang
    /// </summary>
    public class PaginationSearchInput
    {
        private const int MaxPageSize = 100; //Giới hạn tối đa 100 dòng mỗi trang
        private int _page = 1;
        private int _pageSize = 20;
        private string _searchValue = "";
        
        /// <summary>
        /// Trang cần được hiển thị (bắt đầu từ 1)
        /// </summary>
        public int Page 
        { 
            get => _page;
            set => _page = value < 1 ? 1 : value;
        }
        /// <summary>
        /// Số dòng được hiển thị trên mỗi trang
        /// (0 có nghĩa là hiển thị tất cả các dòng trên một trang, tức là không phân trang)
        /// </summary>
        public int PageSize 
        { 
            get => _pageSize; 
            set
            {
                if (value < 0)
                    _pageSize = 0;
                else if (value > MaxPageSize)
                    _pageSize = MaxPageSize;
                else
                    _pageSize = value;
            }
        }
        /// <summary>
        /// Giá trị tìm kiếm (nếu có) được sử dụng để lọc dữ liệu 
        /// (Nếu không có giá trị tìm kiếm, thì để rỗng)
        /// </summary>
        public string SearchValue
        { 
            get => _searchValue; 
            set => _searchValue = value?.Trim() ?? ""; 
        }        
        /// <summary>
        /// Số dòng cần bỏ qua (tính từ dòng đầu tiên của tập dữ liệu) 
        /// để lấy dữ liệu cho trang hiện tại
        /// </summary>
        public int Offset => PageSize > 0 ? (Page - 1) * PageSize : 0;
    }
}

Yêu cầu :
- -construcstor của lớp có tham số đầu vào là conectionstring
- sử dụng thư viện dapper và microsoft dât sqlclient
- lớp này nằm trong namespace SV22T1020368.Datalayers.SqlServer
- viết summary cho lớp và các hàm trong lớp
-  cho interface
 - các interface cụ thể như sau :
 file oder.cs :
 - namespace SV22T1020368.Models.Sales
{
    /// <summary>
    /// Đơn hàng
    /// </summary>
    public class Order
    {
        /// <summary>
        /// Mã đơn hàng
        /// </summary>
        public int OrderID { get; set; }
        /// <summary>
        /// Mã khách hàng
        /// </summary>
        public int? CustomerID { get; set; }
        /// <summary>
        /// Thời điểm đặt hàng (thời điểm tạo đơn hàng)
        /// </summary>
        public DateTime OrderTime { get; set; }
        /// <summary>
        /// Tỉnh/thành giao hàng
        /// </summary>
        public string? DeliveryProvince { get; set; }
        /// <summary>
        /// Địa chỉ giao hàng
        /// </summary>
        public string? DeliveryAddress { get; set; }
        /// <summary>
        /// Mã nhân viên xử lý đơn hàng (người nhận/duyệt đơn hàng)
        /// </summary>
        public int? EmployeeID { get; set; }
        /// <summary>
        /// Thời điểm duyệt đơn hàng (thời điểm nhân viên nhận/duyệt đơn hàng)
        /// </summary>
        public DateTime? AcceptTime { get; set; }
        /// <summary>
        /// Mã người giao hàng
        /// </summary>
        public int? ShipperID { get; set; }
        /// <summary>
        /// Thời điểm người giao hàng nhận đơn hàng để giao
        /// </summary>
        public DateTime? ShippedTime { get; set; }
        /// <summary>
        /// Thời điểm kết thúc đơn hàng
        /// </summary>
        public DateTime? FinishedTime { get; set; }
        /// <summary>
        /// Trạng thái hiện tại của đơn hàng
        /// </summary>
        public OrderStatusEnum Status { get; set; }
    }
}
file oderdetail.cs
 - namespace SV22T1020368.Models.Sales
{
    /// <summary>
    /// Thông tin chi tiết của mặt hàng được bán trong đơn hàng
    /// </summary>
    public class OrderDetail
    {
        /// <summary>
        /// Mã đơn hàng
        /// </summary>
        public int OrderID { get; set; }
        /// <summary>
        /// Mã mặt hàng
        /// </summary>
        public int ProductID { get; set; }
        /// <summary>
        /// Số lượng
        /// </summary>
        public int Quantity { get; set; }
        /// <summary>
        /// Giá bán
        /// </summary>
        public decimal SalePrice { get; set; }
        /// <summary>
        /// Tổng số tiền
        /// </summary>
        public decimal TotalPrice => Quantity * SalePrice;        
    }
}
file OrderDetailViewInfo.cs
 - namespace SV22T1020368.Models.Sales
{
    /// <summary>
    /// DTO hiển thị thông tin chi tiết của mặt hàng trong đơn hàng
    /// </summary>
    public class OrderDetailViewInfo : OrderDetail
    {
        /// <summary>
        /// Tên hàng
        /// </summary>
        public string ProductName { get; set; } = "";
        /// <summary>
        /// Đơn vị tính
        /// </summary>
        public string Unit { get; set; } = "";
        /// <summary>
        /// Tên file ảnh
        /// </summary>
        public string Photo { get; set; } = "";
    }
}

 - file OrderSearchInput.cs
 - using SV22T1020368.Models.Common;

namespace SV22T1020368.Models.Sales
{
    /// <summary>
    /// Đầu vào tìm kiếm, phân trang đơn hàng
    /// </summary>
    public class OrderSearchInput : PaginationSearchInput
    {
        /// <summary>
        /// Trạng thái đơn hàng
        /// </summary>
        public OrderStatusEnum Status { get; set; }
        /// <summary>
        /// Từ ngày (ngày lập đơn hàng)
        /// </summary>
        public DateTime? DateFrom { get; set; }
        /// <summary>
        /// Đến ngày (ngày lập đơn hàng)
        /// </summary>
        public DateTime? DateTo { get; set; }
    }
}

 - file OrderStatusEnum.cs
 - namespace SV22T1020368.Models.Sales
{
    /// <summary>
    /// Định nghĩa các trạng thái của đơn hàng
    /// </summary>
    public enum OrderStatusEnum
    {
        /// <summary>
        /// Đơn hàng bị từ chối
        /// </summary>
        Rejected = -2,
        /// <summary>
        /// Đơn hàng bị hủy
        /// </summary>
        Cancelled = -1,
        /// <summary>
        /// Đơn hàng vừa được tạo, chưa được xử lý
        /// </summary>
        New = 1,
        /// <summary>
        /// Đơn hàng đã được duyệt chấp nhận
        /// </summary>
        Accepted = 2,
        /// <summary>
        /// Đơn hàng đang được giao cho người giao hàng để vận chuyển đến khách hàng
        /// </summary>
        Shipping = 3,
        /// <summary>
        /// Đơn hàng đã hoàn tất (thành công)
        /// </summary>
        Completed = 4
    }
}

 - file OrderStatusExtensions.cs
 - namespace SV22T1020368.Models.Sales
{
    /// <summary>
    /// Mở rộng các phương thức cho enum OrderStatusEnum
    /// </summary>
    public static class OrderStatusExtensions
    {
        /// <summary>
        /// Lấy chuỗi mô tả cho từng trạng thái của đơn hàng
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetDescription(this OrderStatusEnum status)
        {
            return status switch
            {
                OrderStatusEnum.Rejected => "Đơn hàng bị từ chối",
                OrderStatusEnum.Cancelled => "Đơn hàng đã bị hủy",
                OrderStatusEnum.New => "Đơn hàng vừa tạo",
                OrderStatusEnum.Accepted => "Đơn hàng đã được duyệt",
                OrderStatusEnum.Shipping => "Đơn hàng đang được vận chuyển",
                OrderStatusEnum.Completed => "Đơn hàng đã hoàn tất",
                _ => "Không xác định"
            };
        }
    }
}

 - file OrderViewInfo.cs
 - namespace SV22T1020368.Models.Sales
{
    /// <summary>
    /// Thông tin đầy đủ của một đơn hàng (DTO)
    /// </summary>
    public class OrderViewInfo : Order
    {
        /// <summary>
        /// Tên nhân viên phụ trách đơn hàng
        /// </summary>
        public string EmployeeName { get; set; } = "";

        /// <summary>
        /// Tên khách hàng
        /// </summary>
        public string CustomerName { get; set; } = "";
        /// <summary>
        /// Tên giao dịch của khách hàng
        /// </summary>
        public string CustomerContactName { get; set; } = "";
        /// <summary>
        /// Email của khách hàng
        /// </summary>
        public string CustomerEmail { get; set; } = "";
        /// <summary>
        /// Điện thoại khách hàng
        /// </summary>
        public string CustomerPhone { get; set; } = "";
        /// <summary>
        /// Địa chỉ của khách hàng
        /// </summary>
        public string CustomerAddress { get; set; } = "";

        /// <summary>
        /// Tên người giao hàng
        /// </summary>
        public string ShipperName { get; set; } = "";
        /// <summary>
        /// Điện thoại người giao hàng
        /// </summary>
        public string ShipperPhone { get; set; } = "";
    }
}
------------- Các lớp xử lí đã cài đặt--------------------
 - SuppierRepository : IGenericRepository<Supplier>
 - ShipperRepository : IGenericRepository<Shipper>
 - CategoryRepository : IGenericRepository<Category>
 - CustomerRepository : ICustomerRepository<Customer>
 - EmployeeRepository : IEmployeeRepository<Employee>
 - ProductRepository : IProductRepository<Product>
 - OderRepository : IOrderRepository<Order>
 - ProvinceRepository : IDataDictionaryRepository<Province>
 - EmployeeAccountRepository : IUserAccountRepository
 - CustomerAccountRepository : IUserAccountRepository
 - -------------------Chuẩn bị------------------------------------
 - Cài đặt package NewtonSoft.Json cho Admin để hỗ trợ chuyển đổi dữ liệu giữa JSON và object trong C#
 - Tạo thư mục AppCodes trong admin ,coopy file Applicationcontext.cs vào thư mục (chú ý đổi namespace)
 - Sửa lại code của file Program.cs theo mẫu trên clasroom(chú ý:Đổi namespace)
 - Bổ sung cho appetseting .json cấu hình theo mẫu conetionStrings kết nối đến CSDL đến liteCommerceDB
 - Bổ sung lớp configuration đcho bussinesslayer\
 - BỐ sung lớp PartnerDataService trong bussiness layer
    Tìm kiếm và lấy danh sách nhà cung cấp
 -  Lấy thông tin nhà cc
  - bổ sung
  - cập nhật
  - xóa
  - --Viết 
  - ------------Nhược điểm------------------------
  - Khi tìm kiếm , load lại toàn trang => Chỉ cần nạp lại,load lại phần kết quả tìm kiếm 
  - Không lưu lại được cái trangjt hái làm việc (tìm kiếm cái gì, ở đâu,đang ở mục nào)=>Phải lưu cái thông tin tìm kiếm(vị trí làm việc trước)
  - Giair pháp : Sử dụng session để lưu lại điều kiện :
  + Khi thực hiện tìm kiếm ;lưu lại điều kiện vào một biến session
  + Khi vào chức năng để nhập điều kiện tìm kiếm (Index) :Kiểm tra nếu trong session đang lưu điện kiện tìm kiếm thì lấy điều kiên này để dùng,nếu không có thì mới tạo diều kiện mặc định
  + ++++Trong web,Session là gì?
  + ..........................................................
  -- ---Lưu ý : Khi action truyền dữ liệu cho View dưới dạng model: return View(dữ liệu);
  - Phải biết được kiểu dữ liệu của dữ liệu truyền vào  view 
  - Trong view nhận dữ liệu của Action phải khai bảo kiểu dữ liệu bởi lệnh:
                        ----- @model Kiểu__dữ_liệu
  - Trong View dữ liệu mà nhận được từ Action được lưu trong thuộc tính có tên là Model
  - ---------------------Code đã có hiện tổng tiền----------------------
  - using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020368.DataLayers.Interfaces;
using SV22T1020368.Models.Common;
using SV22T1020368.Models.Sales;
using System.Data;

namespace SV22T1020368.DataLayers.SqlServer
{
    public class OrderRepository : IOrderRepository
    {
        private readonly string _connectionString;

        public OrderRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private SqlConnection OpenConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // ================= LIST ORDER (SỬA LỖI TÌM KIẾM TÊN) =================
        public async Task<PagedResult<OrderViewInfo>> ListAsync(OrderSearchInput input)
        {
            using var connection = OpenConnection();

            string sql = @"SELECT o.*,
                      c.CustomerName,
                      c.ContactName CustomerContactName,
                      c.Email CustomerEmail,
                      c.Phone CustomerPhone,
                      c.Address CustomerAddress,
                      e.FullName AS EmployeeName,
                      s.ShipperName,
                      s.Phone ShipperPhone,
                      -- THÊM DÒNG NÀY ĐỂ TÍNH TỔNG TIỀN --
                      //(SELECT SUM(Quantity * SalePrice) 
                      // FROM OrderDetails 
                      // WHERE OrderID = o.OrderID) AS SumOfPrice 
               FROM Orders o
               LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
               LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
               LEFT JOIN Shippers s ON o.ShipperID = s.ShipperID
               WHERE (@Status = 0 OR o.Status = @Status)
               AND (@DateFrom IS NULL OR o.OrderTime >= @DateFrom)
               AND (@DateTo IS NULL OR o.OrderTime <= @DateTo)
               AND (@SearchValue = N'' 
                    OR c.CustomerName LIKE N'%' + @SearchValue + N'%'
                    OR c.Phone LIKE N'%' + @SearchValue + N'%')
               ORDER BY o.OrderTime DESC
               OFFSET @Offset ROWS
               FETCH NEXT @PageSize ROWS ONLY";

            var data = await connection.QueryAsync<OrderViewInfo>(sql, new
            {
                Status = input.Status,
                DateFrom = input.DateFrom,
                DateTo = input.DateTo,
                SearchValue = input.SearchValue ?? "", // Truyền giá trị tìm kiếm vào SQL
                Offset = input.Offset,
                PageSize = input.PageSize
            });

            string countSql = @"SELECT COUNT(*)
                                FROM Orders o
                                LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                                WHERE (@Status = 0 OR o.Status = @Status)
                                AND (@DateFrom IS NULL OR o.OrderTime >= @DateFrom)
                                AND (@DateTo IS NULL OR o.OrderTime <= @DateTo)
                                AND (@SearchValue = N'' 
                                     OR c.CustomerName LIKE N'%' + @SearchValue + N'%')";

            int count = await connection.ExecuteScalarAsync<int>(countSql, new
            {
                input.Status,
                input.DateFrom,
                input.DateTo,
                SearchValue = input.SearchValue ?? ""
            });

            return new PagedResult<OrderViewInfo>()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = count,
                DataItems = data.ToList()
            };
        }

        // ================= GET ORDER =================
        public async Task<OrderViewInfo?> GetAsync(int orderID)
        {
            using var connection = OpenConnection();

            string sql = @"SELECT o.*,
                          c.CustomerName,
                          c.ContactName CustomerContactName,
                          c.Email CustomerEmail,
                          c.Phone CustomerPhone,
                          c.Address CustomerAddress,
                          e.FullName AS EmployeeName,
                          s.ShipperName,
                          s.Phone ShipperPhone,
                          -- THÊM DÒNG NÀY --
                          //(SELECT SUM(Quantity * SalePrice) 
                          // FROM OrderDetails 
                          // WHERE OrderID = o.OrderID) AS SumOfPrice
                   FROM Orders o
                   LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                   LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
                   LEFT JOIN Shippers s ON o.ShipperID = s.ShipperID
                   WHERE o.OrderID = @orderID";

            return await connection.QueryFirstOrDefaultAsync<OrderViewInfo>(sql, new { orderID });
        }
        // ================= ADD ORDER =================
        public async Task<int> AddAsync(Order data)
        {
            using var connection = OpenConnection();

            string sql = @"INSERT INTO Orders
                           (CustomerID, OrderTime, DeliveryProvince, DeliveryAddress, Status)
                           VALUES
                           (@CustomerID, @OrderTime, @DeliveryProvince, @DeliveryAddress, @Status);

                           SELECT CAST(SCOPE_IDENTITY() AS INT)";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        // ================= UPDATE ORDER =================
        public async Task<bool> UpdateAsync(Order data)
        {
            using var connection = OpenConnection();

            string sql = @"UPDATE Orders
                           SET CustomerID = @CustomerID,
                               DeliveryProvince = @DeliveryProvince,
                               DeliveryAddress = @DeliveryAddress,
                               EmployeeID = @EmployeeID,
                               AcceptTime = @AcceptTime,
                               ShipperID = @ShipperID,
                               ShippedTime = @ShippedTime,
                               FinishedTime = @FinishedTime,
                               Status = @Status
                           WHERE OrderID = @OrderID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        // ================= DELETE ORDER =================
        public async Task<bool> DeleteAsync(int orderID)
        {
            using var connection = OpenConnection();

            await connection.ExecuteAsync(
                "DELETE FROM OrderDetails WHERE OrderID=@orderID",
                new { orderID });

            int rows = await connection.ExecuteAsync(
                "DELETE FROM Orders WHERE OrderID=@orderID",
                new { orderID });

            return rows > 0;
        }

        // ================= LIST ORDER DETAILS =================
        public async Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID)
        {
            using var connection = OpenConnection();

            string sql = @"SELECT d.*,
                                  p.ProductName,
                                  p.Unit,
                                  p.Photo
                           FROM OrderDetails d
                           JOIN Products p ON d.ProductID = p.ProductID
                           WHERE d.OrderID = @orderID";

            var data = await connection.QueryAsync<OrderDetailViewInfo>(sql, new { orderID });
            return data.ToList();
        }

        // ================= GET DETAIL =================
        public async Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID)
        {
            using var connection = OpenConnection();

            string sql = @"SELECT d.*,
                                  p.ProductName,
                                  p.Unit,
                                  p.Photo
                           FROM OrderDetails d
                           JOIN Products p ON d.ProductID = p.ProductID
                           WHERE d.OrderID = @orderID AND d.ProductID = @productID";

            return await connection.QueryFirstOrDefaultAsync<OrderDetailViewInfo>(
                sql, new { orderID, productID });
        }

        // ================= ADD DETAIL =================
        public async Task<bool> AddDetailAsync(OrderDetail data)
        {
            using var connection = OpenConnection();

            string sql = @"INSERT INTO OrderDetails
                           (OrderID, ProductID, Quantity, SalePrice)
                           VALUES
                           (@OrderID, @ProductID, @Quantity, @SalePrice)";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        // ================= UPDATE DETAIL =================
        public async Task<bool> UpdateDetailAsync(OrderDetail data)
        {
            using var connection = OpenConnection();

            string sql = @"UPDATE OrderDetails
                           SET Quantity = @Quantity,
                               SalePrice = @SalePrice
                           WHERE OrderID = @OrderID AND ProductID = @ProductID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        // ================= DELETE DETAIL =================
        public async Task<bool> DeleteDetailAsync(int orderID, int productID)
        {
            using var connection = OpenConnection();

            string sql = @"DELETE FROM OrderDetails
                           WHERE OrderID = @orderID
                           AND ProductID = @productID";

            int rows = await connection.ExecuteAsync(sql, new { orderID, productID });
            return rows > 0;
        }
    }
}
Nguyên tắc chung:
 - Người sử dụng cung cấp thông tin để kiểm tra (username+pasword /sinh trắcc học)
 - Hệ thống kiểm tra xem thông tin có hợp lệ không ? nếu hợp lệ cấp cho người dùng một chứng nhận (principal) và giao chứng cho người dùng (cookie)
 - Phía clinet lưu trữ cookie ,và đính kèm cookie (trong phần header )mỗi khi có request lên server 
 - Phía server dựa vào cookie đẻ kiểm tra xem người dùng có hợp lệ không
 - 2 thuật nghĩa :
 - Athentication
 - Athorization 
 - Trong asp.netcore muốn sử dụng auth thì phỉa đăng kí
 - + Để sử dụng cơ chế Athoization  đôi với các Controller hoặc Action,đặt chỉ thị sau ở phía trước:
   +                    [Authorize]
   Trong trươờng hợp cần kiểm tra quyền của người dùng (đã đăng nhâp),sử dụng chỉ thị:
   -  [Athorize(Roles ="Danh sách quyền")]
    - Danh sách quyền :Chuỗi tên các role phân cách cách nhau bằng dấu phẩy.
    - h tao cung cấp các file cho m biết nha:
    - using SV22T1020368.BusinessLayers;
using SV22T1020368.Datalayers.SqlServer;
using SV22T1020368.DataLayers.Interfaces;
using SV22T1020368.DataLayers.SqlServer;
using SV22T1020368.Models.Catalog;
using SV22T1020368.Models.Common;

namespace SV22T1020368.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lý dữ liệu liên quan đến danh mục hàng hóa của hệ thống, 
    /// bao gồm: mặt hàng (Product), thuộc tính của mặt hàng (ProductAttribute) và ảnh của mặt hàng (ProductPhoto).
    /// </summary>
    public static class CatalogDataService
    {
        private static readonly IProductRepository productDB;
        private static readonly IGenericRepository<Category> categoryDB;

        /// <summary>
        /// Constructor
        /// </summary>
        static CatalogDataService()
        {
            categoryDB = new CategoryRepository(Configuration.ConnectionString);
            productDB = new ProductRepository(Configuration.ConnectionString);
        }

        #region Category

        /// <summary>
        /// Tìm kiếm và lấy danh sách loại hàng dưới dạng phân trang.
        /// </summary>
        /// <param name="input">
        /// Thông tin tìm kiếm và phân trang (từ khóa tìm kiếm, trang cần hiển thị, số dòng mỗi trang).
        /// </param>
        /// <returns>
        /// Kết quả tìm kiếm dưới dạng danh sách loại hàng có phân trang.
        /// </returns>
        public static async Task<PagedResult<Category>> ListCategoriesAsync(PaginationSearchInput input)
        {
            return await categoryDB.ListAsync(input);
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một loại hàng dựa vào mã loại hàng.
        /// </summary>
        /// <param name="CategoryID">Mã loại hàng cần tìm.</param>
        /// <returns>
        /// Đối tượng Category nếu tìm thấy, ngược lại trả về null.
        /// </returns>
        public static async Task<Category?> GetCategoryAsync(int CategoryID)
        {
            return await categoryDB.GetAsync(CategoryID);
        }

        /// <summary>
        /// Bổ sung một loại hàng mới vào hệ thống.
        /// </summary>
        /// <param name="data">Thông tin loại hàng cần bổ sung.</param>
        /// <returns>Mã loại hàng được tạo mới.</returns>
        public static async Task<int> AddCategoryAsync(Category data)
        {
            //TODO: Kiểm tra dữ liệu hợp lệ
            return await categoryDB.AddAsync(data);
        }

        /// <summary>
        /// Cập nhật thông tin của một loại hàng.
        /// </summary>
        /// <param name="data">Thông tin loại hàng cần cập nhật.</param>
        /// <returns>
        /// True nếu cập nhật thành công, ngược lại False.
        /// </returns>
        public static async Task<bool> UpdateCategoryAsync(Category data)
        {
            //TODO: Kiểm tra dữ liệu hợp lệ
            return await categoryDB.UpdateAsync(data);
        }

        /// <summary>
        /// Xóa một loại hàng dựa vào mã loại hàng.
        /// </summary>
        /// <param name="CategoryID">Mã loại hàng cần xóa.</param>
        /// <returns>
        /// True nếu xóa thành công, False nếu loại hàng đang được sử dụng
        /// hoặc việc xóa không thực hiện được.
        /// </returns>
        public static async Task<bool> DeleteCategoryAsync(int CategoryID)
        {
            if (await categoryDB.IsUsedAsync(CategoryID))
                return false;

            return await categoryDB.DeleteAsync(CategoryID);
        }

        /// <summary>
        /// Kiểm tra xem một loại hàng có đang được sử dụng trong dữ liệu hay không.
        /// </summary>
        /// <param name="CategoryID">Mã loại hàng cần kiểm tra.</param>
        /// <returns>
        /// True nếu loại hàng đang được sử dụng, ngược lại False.
        /// </returns>
        public static async Task<bool> IsUsedCategoryAsync(int CategoryID)
        {
            return await categoryDB.IsUsedAsync(CategoryID);
        }

        #endregion

        #region Product

        /// <summary>
        /// Tìm kiếm và lấy danh sách mặt hàng dưới dạng phân trang.
        /// </summary>
        /// <param name="input">
        /// Thông tin tìm kiếm và phân trang mặt hàng.
        /// </param>
        /// <returns>
        /// Kết quả tìm kiếm dưới dạng danh sách mặt hàng có phân trang.
        /// </returns>
        public static async Task<PagedResult<Product>> ListProductsAsync(ProductSearchInput input)
        {
            return await productDB.ListAsync(input);
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một mặt hàng.
        /// </summary>
        /// <param name="productID">Mã mặt hàng cần tìm.</param>
        /// <returns>
        /// Đối tượng Product nếu tìm thấy, ngược lại trả về null.
        /// </returns>
        public static async Task<Product?> GetProductAsync(int productID)
        {
            return await productDB.GetAsync(productID);
        }

        /// <summary>
        /// Bổ sung một mặt hàng mới vào hệ thống.
        /// </summary>
        /// <param name="data">Thông tin mặt hàng cần bổ sung.</param>
        /// <returns>Mã mặt hàng được tạo mới.</returns>
        public static async Task<int> AddProductAsync(Product data)
        {
            //TODO: Kiểm tra dữ liệu hợp lệ
            return await productDB.AddAsync(data);
        }

        /// <summary>
        /// Cập nhật thông tin của một mặt hàng.
        /// </summary>
        /// <param name="data">Thông tin mặt hàng cần cập nhật.</param>
        /// <returns>
        /// True nếu cập nhật thành công, ngược lại False.
        /// </returns>
        public static async Task<bool> UpdateProductAsync(Product data)
        {
            //TODO: Kiểm tra dữ liệu hợp lệ
            return await productDB.UpdateAsync(data);
        }

        /// <summary>
        /// Xóa một mặt hàng dựa vào mã mặt hàng.
        /// </summary>
        /// <param name="productID">Mã mặt hàng cần xóa.</param>
        /// <returns>
        /// True nếu xóa thành công, False nếu mặt hàng đang được sử dụng
        /// hoặc việc xóa không thực hiện được.
        /// </returns>
        public static async Task<bool> DeleteProductAsync(int productID)
        {
            if (await productDB.IsUsedAsync(productID))
                return false;

            return await productDB.DeleteAsync(productID);
        }

        /// <summary>
        /// Kiểm tra xem một mặt hàng có đang được sử dụng trong dữ liệu hay không.
        /// </summary>
        /// <param name="productID">Mã mặt hàng cần kiểm tra.</param>
        /// <returns>
        /// True nếu mặt hàng đang được sử dụng, ngược lại False.
        /// </returns>
        public static async Task<bool> IsUsedProductAsync(int productID)
        {
            return await productDB.IsUsedAsync(productID);
        }

        #endregion

        #region ProductAttribute

        /// <summary>
        /// Lấy danh sách các thuộc tính của một mặt hàng.
        /// </summary>
        /// <param name="productID">Mã mặt hàng.</param>
        /// <returns>
        /// Danh sách các thuộc tính của mặt hàng.
        /// </returns>
        public static async Task<List<ProductAttribute>> ListAttributesAsync(int productID)
        {
            return await productDB.ListAttributesAsync(productID);
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một thuộc tính của mặt hàng.
        /// </summary>
        /// <param name="attributeID">Mã thuộc tính.</param>
        /// <returns>
        /// Đối tượng ProductAttribute nếu tìm thấy, ngược lại trả về null.
        /// </returns>
        public static async Task<ProductAttribute?> GetAttributeAsync(long attributeID)
        {
            return await productDB.GetAttributeAsync(attributeID);
        }

        /// <summary>
        /// Bổ sung một thuộc tính mới cho mặt hàng.
        /// </summary>
        /// <param name="data">Thông tin thuộc tính cần bổ sung.</param>
        /// <returns>Mã thuộc tính được tạo mới.</returns>
        public static async Task<long> AddAttributeAsync(ProductAttribute data)
        {
            //TODO: Kiểm tra dữ liệu hợp lệ
            return await productDB.AddAttributeAsync(data);
        }

        /// <summary>
        /// Cập nhật thông tin của một thuộc tính mặt hàng.
        /// </summary>
        /// <param name="data">Thông tin thuộc tính cần cập nhật.</param>
        /// <returns>
        /// True nếu cập nhật thành công, ngược lại False.
        /// </returns>
        public static async Task<bool> UpdateAttributeAsync(ProductAttribute data)
        {
            return await productDB.UpdateAttributeAsync(data);
        }

        /// <summary>
        /// Xóa một thuộc tính của mặt hàng.
        /// </summary>
        /// <param name="attributeID">Mã thuộc tính cần xóa.</param>
        /// <returns>
        /// True nếu xóa thành công, ngược lại False.
        /// </returns>
        public static async Task<bool> DeleteAttributeAsync(long attributeID)
        {
            return await productDB.DeleteAttributeAsync(attributeID);
        }

        #endregion

        #region ProductPhoto

        /// <summary>
        /// Lấy danh sách ảnh của một mặt hàng.
        /// </summary>
        /// <param name="productID">Mã mặt hàng.</param>
        /// <returns>
        /// Danh sách ảnh của mặt hàng.
        /// </returns>
        public static async Task<List<ProductPhoto>> ListPhotosAsync(int productID)
        {
            return await productDB.ListPhotosAsync(productID);
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một ảnh của mặt hàng.
        /// </summary>
        /// <param name="photoID">Mã ảnh.</param>
        /// <returns>
        /// Đối tượng ProductPhoto nếu tìm thấy, ngược lại trả về null.
        /// </returns>
        public static async Task<ProductPhoto?> GetPhotoAsync(long photoID)
        {
            return await productDB.GetPhotoAsync(photoID);
        }

        /// <summary>
        /// Bổ sung một ảnh mới cho mặt hàng.
        /// </summary>
        /// <param name="data">Thông tin ảnh cần bổ sung.</param>
        /// <returns>Mã ảnh được tạo mới.</returns>
        public static async Task<long> AddPhotoAsync(ProductPhoto data)
        {
            return await productDB.AddPhotoAsync(data);
        }

        /// <summary>
        /// Cập nhật thông tin của một ảnh mặt hàng.
        /// </summary>
        /// <param name="data">Thông tin ảnh cần cập nhật.</param>
        /// <returns>
        /// True nếu cập nhật thành công, ngược lại False.
        /// </returns>
        public static async Task<bool> UpdatePhotoAsync(ProductPhoto data)
        {
            return await productDB.UpdatePhotoAsync(data);
        }

        /// <summary>
        /// Xóa một ảnh của mặt hàng.
        /// </summary>
        /// <param name="photoID">Mã ảnh cần xóa.</param>
        /// <returns>
        /// True nếu xóa thành công, ngược lại False.
        /// </returns>
        public static async Task<bool> DeletePhotoAsync(long photoID)
        {
            return await productDB.DeletePhotoAsync(photoID);
        }

        #endregion
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SV22T1020368.BusinessLayers
{
   
       /// <summary>
       /// lớp này lưu trữ các thông tin cấu hình sử dụng trong Bussines Layer
       /// </summary>
    public class  Configuration
    {
        private static string _connectionString = "";
        /// <summary>
        /// Hàm có chức năng khởi tạo cấu hình cho Bussiness Layeer
        /// Hàm này phải được gọi trước khi chạy ứng dụng
        /// </summary>
        /// <param name="connectionString"></param>
        public static void Initialize(string connectionString)
        {
            _connectionString = connectionString;
        }
        /// <summary>
        /// Lấy chuỗi tham số kết nối đến csdl
        /// </summary>
        public static string ConnectionString => _connectionString;

    }
}
using SV22T1020368.BusinessLayers;
using SV22T1020368.DataLayers.Interfaces;
using SV22T1020368.DataLayers.SqlServer;
using SV22T1020368.Models.DataDictionary;
using System.Threading.Tasks;

namespace SV22T1020368.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lý dữ liệu liên quan đến từ điển dữ liệu
    /// </summary>
    public static class DictionaryDataService
    {
        private static readonly IDataDictionaryRepository<Province> provinceDB;

        /// <summary>
        /// Ctor
        /// </summary>
        static DictionaryDataService()
        {
            provinceDB = new ProvinceRepository(Configuration.ConnectionString);
        }
        /// <summary>
        /// Lấy danh sách tỉnh thành
        /// </summary>
        /// <returns></returns>
        public static async Task<List<Province>> ListProvincesAsync()
        {
            return await provinceDB.ListAsync();
        }
    }
}
using SV22T1020368.BusinessLayers;
using SV22T1020368.DataLayers.Interfaces;
using SV22T1020368.DataLayers.SqlServer;
using SV22T1020368.Models.Common;
using SV22T1020368.Models.HR;

namespace SV22T1020368.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lý dữ liệu liên quan đến nhân sự của hệ thống    
    /// </summary>
    public static class HRDataService
    {
        private static readonly IEmployeeRepository employeeDB;

        /// <summary>
        /// Constructor
        /// </summary>
        static HRDataService()
        {
            employeeDB = new EmployeeRepository(Configuration.ConnectionString);
        }

        #region Employee

        /// <summary>
        /// Tìm kiếm và lấy danh sách nhân viên dưới dạng phân trang.
        /// </summary>
        /// <param name="input">
        /// Thông tin tìm kiếm và phân trang (từ khóa tìm kiếm, trang cần hiển thị, số dòng mỗi trang).
        /// </param>
        /// <returns>
        /// Kết quả tìm kiếm dưới dạng danh sách nhân viên có phân trang.
        /// </returns>
        public static async Task<PagedResult<Employee>> ListEmployeesAsync(PaginationSearchInput input)
        {
            return await employeeDB.ListAsync(input);
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một nhân viên dựa vào mã nhân viên.
        /// </summary>
        /// <param name="employeeID">Mã nhân viên cần tìm.</param>
        /// <returns>
        /// Đối tượng Employee nếu tìm thấy, ngược lại trả về null.
        /// </returns>
        public static async Task<Employee?> GetEmployeeAsync(int employeeID)
        {
            return await employeeDB.GetAsync(employeeID);
        }

        /// <summary>
        /// Bổ sung một nhân viên mới vào hệ thống.
        /// </summary>
        /// <param name="data">Thông tin nhân viên cần bổ sung.</param>
        /// <returns>Mã nhân viên được tạo mới.</returns>
        public static async Task<int> AddEmployeeAsync(Employee data)
        {
            //TODO: Kiểm tra dữ liệu hợp lệ
            return await employeeDB.AddAsync(data);
        }

        /// <summary>
        /// Cập nhật thông tin của một nhân viên.
        /// </summary>
        /// <param name="data">Thông tin nhân viên cần cập nhật.</param>
        /// <returns>
        /// True nếu cập nhật thành công, ngược lại False.
        /// </returns>
        public static async Task<bool> UpdateEmployeeAsync(Employee data)
        {
            //TODO: Kiểm tra dữ liệu hợp lệ
            return await employeeDB.UpdateAsync(data);
        }

        /// <summary>
        /// Xóa một nhân viên dựa vào mã nhân viên.
        /// </summary>
        /// <param name="employeeID">Mã nhân viên cần xóa.</param>
        /// <returns>
        /// True nếu xóa thành công, False nếu nhân viên đang được sử dụng
        /// hoặc việc xóa không thực hiện được.
        /// </returns>
        public static async Task<bool> DeleteEmployeeAsync(int employeeID)
        {
            if (await employeeDB.IsUsedAsync(employeeID))
                return false;

            return await employeeDB.DeleteAsync(employeeID);
        }

        /// <summary>
        /// Kiểm tra xem một nhân viên có đang được sử dụng trong dữ liệu hay không.
        /// </summary>
        /// <param name="employeeID">Mã nhân viên cần kiểm tra.</param>
        /// <returns>
        /// True nếu nhân viên đang được sử dụng, ngược lại False.
        /// </returns>
        public static async Task<bool> IsUsedEmployeeAsync(int employeeID)
        {
            return await employeeDB.IsUsedAsync(employeeID);
        }

        /// <summary>
        /// Kiểm tra xem email của nhân viên có hợp lệ không
        /// (không bị trùng với email của nhân viên khác).
        /// </summary>
        /// <param name="email">Địa chỉ email cần kiểm tra.</param>
        /// <param name="employeeID">
        /// Nếu employeeID = 0: kiểm tra email đối với nhân viên mới.
        /// Nếu employeeID khác 0: kiểm tra email của nhân viên có mã là employeeID.
        /// </param>
        /// <returns>
        /// True nếu email hợp lệ (không trùng), ngược lại False.
        /// </returns>
        public static async Task<bool> ValidateEmployeeEmailAsync(string email, int employeeID = 0)
        {
            return await employeeDB.ValidateEmailAsync(email, employeeID);
        }

        #endregion
    }
}
using SV22T1020368.Datalayers.SqlServer;
using SV22T1020368.DataLayers.Interfaces;
using SV22T1020368.Models.Common;
using SV22T1020368.Models.Partner;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SV22T1020368.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lí dữ liệu liên quan đến các đối tác của hệ thống
    /// Bao gồm:
    /// - Nhà cung cấp (Supplier)
    /// - Khách hàng (Customer)
    /// - Đơn vị vận chuyển (Shipper)
    /// </summary>
    public static class PartnerDataService
    {
        private static readonly IGenericRepository<Supplier> supplierDB;
        private static readonly IGenericRepository<Shipper> shipperDB;
        private static readonly ICustomerRepository customerDB;

    /// <summary>
    /// Constructor khởi tạo các repository sử dụng trong lớp
    /// </summary>
    static PartnerDataService()
        {
            supplierDB = new SupplierRepository(Configuration.ConnectionString);
            shipperDB = new ShipperRepository(Configuration.ConnectionString);
            customerDB = new CustomerRepository(Configuration.ConnectionString);
        }

        #region Supplier

        /// <summary>
        /// Lấy danh sách nhà cung cấp dưới dạng phân trang
        /// </summary>
        public static async Task<PagedResult<Supplier>> ListSuppliersAsync(PaginationSearchInput input)
        {
            return await supplierDB.ListAsync(input);
        }

        /// <summary>
        /// Lấy thông tin một nhà cung cấp theo mã
        /// </summary>
        public static async Task<Supplier?> GetSupplierAsync(int supplierID)
        {
            return await supplierDB.GetAsync(supplierID);
        }

        /// <summary>
        /// Bổ sung một nhà cung cấp mới
        /// </summary>
        public static async Task<int> AddSupplierAsync(Supplier supplier)
        {
            return await supplierDB.AddAsync(supplier);
        }

        /// <summary>
        /// Cập nhật thông tin nhà cung cấp
        /// </summary>
        public static async Task<bool> UpdateSupplierAsync(Supplier supplier)
        {
            return await supplierDB.UpdateAsync(supplier);
        }

        /// <summary>
        /// Xóa nhà cung cấp
        /// </summary>
        public static async Task<bool> DeleteSupplierAsync(int supplierID)
        {
            if (await supplierDB.IsUsedAsync(supplierID))
                return false;

            return await supplierDB.DeleteAsync(supplierID);
        }

        /// <summary>
        /// Kiểm tra nhà cung cấp có đang được sử dụng hay không
        /// </summary>
        public static async Task<bool> IsUsedSupplierAsync(int supplierID)
        {
            return await supplierDB.IsUsedAsync(supplierID);
        }

        #endregion


        #region Shipper

        /// <summary>
        /// Lấy danh sách đơn vị vận chuyển dưới dạng phân trang
        /// </summary>
        public static async Task<PagedResult<Shipper>> ListShippersAsync(PaginationSearchInput input)
        {
            return await shipperDB.ListAsync(input);
        }

        /// <summary>
        /// Lấy thông tin một đơn vị vận chuyển theo mã
        /// </summary>
        public static async Task<Shipper?> GetShipperAsync(int shipperID)
        {
            return await shipperDB.GetAsync(shipperID);
        }

        /// <summary>
        /// Bổ sung đơn vị vận chuyển mới
        /// </summary>
        public static async Task<int> AddShipperAsync(Shipper shipper)
        {
            return await shipperDB.AddAsync(shipper);
        }

        /// <summary>
        /// Cập nhật thông tin đơn vị vận chuyển
        /// </summary>
        public static async Task<bool> UpdateShipperAsync(Shipper shipper)
        {
            return await shipperDB.UpdateAsync(shipper);
        }

        /// <summary>
        /// Xóa đơn vị vận chuyển
        /// </summary>
        public static async Task<bool> DeleteShipperAsync(int shipperID)
        {
            if (await shipperDB.IsUsedAsync(shipperID))
                return false;

            return await shipperDB.DeleteAsync(shipperID);
        }

        /// <summary>
        /// Kiểm tra đơn vị vận chuyển có đang được sử dụng hay không
        /// </summary>
        public static async Task<bool> IsUsedShipperAsync(int shipperID)
        {
            return await shipperDB.IsUsedAsync(shipperID);
        }

        #endregion


        #region Customer

        /// <summary>
        /// Lấy danh sách khách hàng dưới dạng phân trang
        /// </summary>
        public static async Task<PagedResult<Customer>> ListCustomersAsync(PaginationSearchInput input)
        {
            return await customerDB.ListAsync(input);
        }

        /// <summary>
        /// Lấy thông tin một khách hàng theo mã
        /// </summary>
        public static async Task<Customer?> GetCustomerAsync(int customerID)
        {
            return await customerDB.GetAsync(customerID);
        }

        /// <summary>
        /// Bổ sung khách hàng mới
        /// </summary>
        public static async Task<int> AddCustomerAsync(Customer customer)
        {
            return await customerDB.AddAsync(customer);
        }

        /// <summary>
        /// Cập nhật thông tin khách hàng
        /// </summary>
        public static async Task<bool> UpdateCustomerAsync(Customer customer)
        {
            return await customerDB.UpdateAsync(customer);
        }

        /// <summary>
        /// Xóa khách hàng
        /// </summary>
        public static async Task<bool> DeleteCustomerAsync(int customerID)
        {
            if (await customerDB.IsUsedAsync(customerID))
                return false;

            return await customerDB.DeleteAsync(customerID);
        }

        /// <summary>
        /// Kiểm tra khách hàng có đang được sử dụng hay không
        /// </summary>
        public static async Task<bool> IsUsedCustomerAsync(int customerID)
        {
            return await customerDB.IsUsedAsync(customerID);
        }
        public static async Task<bool> ValidateCustomerEmailAsync(string email, int customerID = 0)
        {
            // Phải gọi customerDB mới đúng
            return await customerDB.IsUsedAsync(customerID); // Hoặc hàm kiểm tra email trong Repository của bạn
        }
        #endregion
    }


}
using SV22T1020368.BusinessLayers;
using SV22T1020368.DataLayers.Interfaces;
using SV22T1020368.DataLayers.SqlServer;
using SV22T1020368.Models.Common;
using SV22T1020368.Models.Sales;

namespace SV22T1020368.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lý dữ liệu liên quan đến bán hàng
    /// bao gồm: đơn hàng (Order) và chi tiết đơn hàng (OrderDetail).
    /// </summary>
    public static class SalesDataService
    {
        private static readonly IOrderRepository orderDB;

        /// <summary>
        /// Constructor
        /// </summary>
        static SalesDataService()
        {
            orderDB = new OrderRepository(Configuration.ConnectionString);
        }

        #region Order

        /// <summary>
        /// Tìm kiếm và lấy danh sách đơn hàng dưới dạng phân trang
        /// </summary>
        public static async Task<PagedResult<OrderViewInfo>> ListOrdersAsync(OrderSearchInput input)
        {
            return await orderDB.ListAsync(input);
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một đơn hàng
        /// </summary>
        public static async Task<OrderViewInfo?> GetOrderAsync(int orderID)
        {
            return await orderDB.GetAsync(orderID);
        }

        /// <summary>
        /// Tạo đơn hàng mới
        /// </summary>
        public static async Task<int> AddOrderAsync(Order data)
        {
            data.Status = OrderStatusEnum.New;
            data.OrderTime = DateTime.Now;

            return await orderDB.AddAsync(data);
        }
        ///sửa lại cái này nữa

        /// <summary>
        /// Cập nhật thông tin đơn hàng
        /// </summary>
        public static async Task<bool> UpdateOrderAsync(Order data)
        {
            //TODO: Kiểm tra dữ liệu và trạng thái đơn hàng trước khi cập nhật
            return await orderDB.UpdateAsync(data);
        }

        /// <summary>
        /// Xóa đơn hàng
        /// </summary>
        public static async Task<bool> DeleteOrderAsync(int orderID)
        {
            //TODO: Kiểm tra trạng thái đơn hàng trước khi xóa
            return await orderDB.DeleteAsync(orderID);
        }

        #endregion

        #region Order Status Processing

        /// <summary>
        /// Duyệt đơn hàng
        /// </summary>
        public static async Task<bool> AcceptOrderAsync(int orderID, int employeeID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New)
                return false;

            order.EmployeeID = employeeID;
            order.AcceptTime = DateTime.Now;
            order.Status = OrderStatusEnum.Accepted;

            return await orderDB.UpdateAsync(order);
        }

        /// <summary>
        /// Từ chối đơn hàng
        /// </summary>
        public static async Task<bool> RejectOrderAsync(int orderID, int employeeID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New)
                return false;

            order.EmployeeID = employeeID;
            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Rejected;

            return await orderDB.UpdateAsync(order);
        }

        /// <summary>
        /// Hủy đơn hàng
        /// </summary>
        public static async Task<bool> CancelOrderAsync(int orderID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New &&
                order.Status != OrderStatusEnum.Accepted)
                return false;

            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Cancelled;

            return await orderDB.UpdateAsync(order);
        }

        /// <summary>
        /// Giao đơn hàng cho người giao hàng
        /// </summary>
        public static async Task<bool> ShipOrderAsync(int orderID, int shipperID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.Accepted)
                return false;

            order.ShipperID = shipperID;
            order.ShippedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Shipping;

            return await orderDB.UpdateAsync(order);
        }

        /// <summary>
        /// Hoàn tất đơn hàng
        /// </summary>
        public static async Task<bool> CompleteOrderAsync(int orderID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.Shipping)
                return false;

            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Completed;

            return await orderDB.UpdateAsync(order);
        }

        #endregion

        #region Order Detail

        /// <summary>
        /// Lấy danh sách mặt hàng của đơn hàng
        /// </summary>
        public static async Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID)
        {
            return await orderDB.ListDetailsAsync(orderID);
        }

        /// <summary>
        /// Lấy thông tin một mặt hàng trong đơn hàng
        /// </summary>
        public static async Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID)
        {
            return await orderDB.GetDetailAsync(orderID, productID);
        }

        /// <summary>
        /// Thêm mặt hàng vào đơn hàng
        /// </summary>
        public static async Task<bool> AddDetailAsync(OrderDetail data)
        {
            //TODO: Kiểm tra dữ liệu và trạng thái đơn hàng trước khi thêm mặt hàng
            return await orderDB.AddDetailAsync(data);
        }

        /// <summary>
        /// Cập nhật mặt hàng trong đơn hàng
        /// </summary>
        public static async Task<bool> UpdateDetailAsync(OrderDetail data)
        {
            //TODO: Kiểm tra dữ liệu và trạng thái đơn hàng trước khi cập nhật mặt hàng
            return await orderDB.UpdateDetailAsync(data);
        }

        /// <summary>
        /// Xóa mặt hàng khỏi đơn hàng
        /// </summary>
        public static async Task<bool> DeleteDetailAsync(int orderID, int productID)
        {
            //TODO: Kiểm tra trạng thái đơn hàng trước khi xóa mặt hàng
            return await orderDB.DeleteDetailAsync(orderID, productID);
        }

        #endregion
    }
}