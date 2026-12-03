namespace PO.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using PO.MODELS;


public class CategoriesCRUDOperations
{
        private readonly string _connectionString =
            @"Server=AMRUTHA96535W2\SQLEXPRESS;
              Database=AdoDotNetDB;
              Integrated Security=True;
              TrustServerCertificate=True;";

        // 1. GET ALL CATEGORIES
        public List<Category> GetAllCategories()
        {
            List<Category> categories = new List<Category>();

            using (SqlConnection CN =
                   new SqlConnection(_connectionString))
            {
                CN.Open();

                using (SqlCommand CMD = new SqlCommand())
                {
                    CMD.Connection = CN;
                    CMD.CommandType = CommandType.StoredProcedure;
                    CMD.CommandText = "GetAllCategories";

                    using (SqlDataReader DR = CMD.ExecuteReader())
                    {
                        while (DR.Read())
                        {
                            Category category = new Category()
                            {
                                CategoryId = Convert.ToInt32(DR["CategoryId"]),
                                CategoryName = DR["CategoryName"].ToString()!,
                                Description = DR["Description"].ToString()!
                            };

                            categories.Add(category);
                        }
                    }
                }
            }

            return categories;
        }

        // 2. INSERT CATEGORY
        public int AddCategory(Category category)
        {
            using (SqlConnection CN =
                   new SqlConnection(_connectionString))
            {
                CN.Open();

                using (SqlCommand CMD = new SqlCommand())
                {
                    CMD.Connection = CN;
                    CMD.CommandType = CommandType.StoredProcedure;
                    CMD.CommandText = "InsertCategory";

                    CMD.Parameters.AddWithValue(
                        "@CategoryName", category.CategoryName);

                    CMD.Parameters.AddWithValue(
                        "@Description", category.Description);

                    int result = CMD.ExecuteNonQuery();

                    return result;
                }
            }
        }

        // 3. GET CATEGORY BY ID
        public Category? GetCategoryById(int categoryId)
        {
            using (SqlConnection CN =
                   new SqlConnection(_connectionString))
            {
                CN.Open();

                using (SqlCommand CMD = new SqlCommand())
                {
                    CMD.Connection = CN;
                    CMD.CommandType = CommandType.StoredProcedure;
                    CMD.CommandText = "GetCategoryById";

                    CMD.Parameters.AddWithValue(
                        "@CategoryId", categoryId);

                    using (SqlDataReader DR = CMD.ExecuteReader())
                    {
                        if (DR.Read())
                        {
                            Category category = new Category()
                            {
                                CategoryId = Convert.ToInt32(DR["CategoryId"]),
                                CategoryName = DR["CategoryName"].ToString()!,
                                Description = DR["Description"].ToString()!
                            };

                            return category;
                        }
                    }
                }
            }

            return null;
        }

        // 4. UPDATE CATEGORY
        public int UpdateCategory(Category category)
        {
            using (SqlConnection CN =
                   new SqlConnection(_connectionString))
            {
                CN.Open();

                using (SqlCommand CMD = new SqlCommand())
                {
                    CMD.Connection = CN;
                    CMD.CommandType = CommandType.StoredProcedure;
                    CMD.CommandText = "UpdateCategory";

                    CMD.Parameters.AddWithValue(
                        "@CategoryId", category.CategoryId);

                    CMD.Parameters.AddWithValue(
                        "@CategoryName", category.CategoryName);

                    CMD.Parameters.AddWithValue(
                        "@Description", category.Description);

                    int result = CMD.ExecuteNonQuery();

                    return result;
                }
            }
        }

        // 5. DELETE CATEGORY
        public int DeleteCategory(int categoryId)
        {
            using (SqlConnection CN =
                   new SqlConnection(_connectionString))
            {
                CN.Open();

                using (SqlCommand CMD = new SqlCommand())
                {
                    CMD.Connection = CN;
                    CMD.CommandType = CommandType.StoredProcedure;
                    CMD.CommandText = "DeleteCategory";

                    CMD.Parameters.AddWithValue(
                        "@CategoryId", categoryId);

                    int result = CMD.ExecuteNonQuery();

                    return result;
                }
            }
        }
    }






