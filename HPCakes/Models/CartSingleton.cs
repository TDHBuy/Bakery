using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HPCakes.Models
{
	public class CartSingleton
	{
		private static CartSingleton _instance;
		private static readonly object _lock = new object();

		private List<product> cartItems; // Danh sách sản phẩm trong giỏ hàng

		// Constructor private để ngăn việc tạo instance từ bên ngoài
		private CartSingleton()
		{
			cartItems = new List<product>();
		}

		// Phương thức để lấy instance duy nhất của class
		public static CartSingleton Instance
		{
			get
			{
				lock (_lock)
				{
					if (_instance == null)
					{
						_instance = new CartSingleton();
					}
					return _instance;
				}
			}
		}

		// Thêm sản phẩm vào giỏ hàng
		public void AddToCart(product item)
		{
			cartItems.Add(item);
		}

		// Xóa sản phẩm khỏi giỏ hàng
		public void RemoveFromCart(int productId)
		{
			var item = cartItems.FirstOrDefault(p => p.id == productId);
			if (item != null)
			{
				cartItems.Remove(item);
			}
		}

		// Lấy danh sách sản phẩm trong giỏ hàng
		public List<product> GetCartItems()
		{
			return cartItems;
		}

		// Xóa toàn bộ giỏ hàng
		public void ClearCart()
		{
			cartItems.Clear();
		}
	}
}