using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using PO.MODELS;

namespace PO.DAL
{
    public class ProductsCRUDOperations
    {
        private readonly string _connectionString =
       @"Server=AMRUTHA96535W2\SQLEXPRESS;
          Database=AdoDotNetDB;
          Integrated Security=True;
          TrustServerCertificate=True;";

        // 1. GET ALL PRODUCTS
        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();

            using (SqlConnection CN =
                   new SqlConnection(_connectionString))
            {
                CN.Open();

                using (SqlCommand CMD = new SqlCommand())
                {
                    CMD.Connection = CN;
                    CMD.CommandType = CommandType.StoredProcedure;
                    CMD.CommandText = "GetAllProducts";

                    using (SqlDataReader DR = CMD.ExecuteReader())
                    {
                        while (DR.Read())
                        {
                            Product product = new Product()
                            {
                                ProductId = Convert.ToInt32(DR["ProductId"]),
                                ProductName = DR["ProductName"].ToString()!,
                                Price = Convert.ToDecimal(DR["Price"]),
                                CategoryId = Convert.ToInt32(DR["CategoryId"]),
                                EmpId = Convert.ToInt32(DR["EmpId"])
                            };

                            products.Add(product);
                        }
                    }
                }
            }

            return products;
        }

        // 2. INSERT PRODUCT
        public int AddProduct(Product product)
        {
            using (SqlConnection CN =
                   new SqlConnection(_connectionString))
            {
                CN.Open();

                using (SqlCommand CMD = new SqlCommand())
                {
                    CMD.Connection = CN;
                    CMD.CommandType = CommandType.StoredProcedure;
                    CMD.CommandText = "InsertProduct";

                    CMD.Parameters.AddWithValue(
                        "@ProductName", product.ProductName);

                    CMD.Parameters.AddWithValue(
                        "@Price", product.Price);

                    CMD.Parameters.AddWithValue(
                        "@CategoryId", product.CategoryId);

                    CMD.Parameters.AddWithValue(
                        "@EmpId", product.EmpId);

                    int result = CMD.ExecuteNonQuery();

                    return result;
                }
            }
        }
    }
}
