using PO.DAL;
using PO.MODELS;

namespace PO.UI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // CustomerCRUDOperations customerCurd = new CustomerCRUDOperations();
            /*var customers = customerCurd.GetAllCustomers();
            foreach (var customer in customers)
            {
                Console.WriteLine($"Customer Id {customer.CustomerId}, Contact Name is {customer.ContactName} lives in city {customer.City}!");
            }
            Console.WriteLine();
            var customerDetail = customerCurd.GetCustomerDetails(3);
            Console.WriteLine($"Customer Id {customerDetail.CustomerId}, Contact Name is {customerDetail.ContactName} lives in city {customerDetail.City}!");
            */
            //Console.WriteLine("Register New Customer");
            //Customer cust1 = new Customer()
            //{
            //    ContactName = "John Mark",
            //    City = "Berlin"
            //};
            //int result = customerCurd.InsertCustomer(cust1);
            //if (result>0)
            //{
            //    Console.WriteLine("Customer Registration Successful!");
            //}
            //else
            //{
            //    Console.WriteLine("Customer Registration unsuccessful!");
            //}
            //Console.WriteLine("Modify Customer Information!");
            //Customer cust2 = new Customer()
            //{
            //    CustomerId=7,
            //    ContactName = "John Mark",
            //    City = "Delhi"
            //};
            //int updateResult = customerCurd.UpdateCustomer(cust2);
            //if (updateResult > 0)
            //{
            //    Console.WriteLine("Customer Update Successful!");
            //}
            //else
            //{
            //    Console.WriteLine("Customer Update unsuccessful!");
            //}
            /* Console.WriteLine("Delete Customer Information!");

             int updateResult = customerCurd.DeleteCustomer(7);
             if (updateResult > 0)
             {
                 Console.WriteLine("Customer Removed Successful!");
             }
             else
             {
                 Console.WriteLine("Customer Not Removed!");
             }*/

            // EmployeeCRUDOperations empcurd =
            // new EmployeeCRUDOperations();

            /* var Empval = empcurd.GetAllEmployees();

             foreach (var employee in Empval)
             {
                 Console.WriteLine(
                     $"Employee Id: {employee.EmpId}, " +
                     $"Employee Name: {employee.EmpName}, " +
                     $"Email: {employee.Email}, " +
                     $"Salary: {employee.Salary}");
             }

             Console.WriteLine();*/

            /*employees emp = new employees();

            Console.Write("Enter Employee Name: ");
            emp.EmpName = Console.ReadLine();

            Console.Write("Enter Email: ");
            emp.Email = Console.ReadLine();

            Console.Write("Enter Salary: ");
            emp.Salary = Convert.ToDecimal(Console.ReadLine());

            int result = empcurd.AddEmployee(emp);

            if (result > 0)
            {
                Console.WriteLine("Employee Inserted Successfully!");
            }
            else
            {
                Console.WriteLine("Employee Not Inserted!");
            }
            */
            /* EmployeeCRUDOperations empcurd =
     new EmployeeCRUDOperations();

             employees emp = new employees();

             Console.Write("Enter Employee ID to Update: ");
             emp.EmpId = Convert.ToInt32(Console.ReadLine());

             Console.Write("Enter New Employee Name: ");
             emp.EmpName = Console.ReadLine();

             Console.Write("Enter New Email: ");
             emp.Email = Console.ReadLine();

             Console.Write("Enter New Salary: ");
             emp.Salary = Convert.ToDecimal(Console.ReadLine());

             int result = empcurd.UpdateEmployee(emp);

             if (result > 0)
             {
                 Console.WriteLine("Employee Updated Successfully!");
             }
             else
             {
                 Console.WriteLine("Employee Not Found!");
             }*/
            /* EmployeeCRUDOperations empcurd =
       new EmployeeCRUDOperations();

             Console.Write("Enter Employee ID to Delete: ");

             int empId = Convert.ToInt32(Console.ReadLine());

             int result = empcurd.DeleteEmployee(empId);

             if (result > 0)
             {
                 Console.WriteLine("Employee Deleted Successfully!");
             }
             else
             {
                 Console.WriteLine("Employee Not Found!");
             }*/
            CategoriesCRUDOperations categoryCrud =
        new CategoriesCRUDOperations();

            /*  // 1. GET ALL CATEGORIES
              var categories = categoryCrud.GetAllCategories();

              foreach (var category in categories)
              {
                  Console.WriteLine(
                      $"Category Id: {category.CategoryId}, " +
                      $"Category Name: {category.CategoryName}, " +
                      $"Description: {category.Description}");
              }

              Console.WriteLine();
            */
            /*2. GET CATEGORY BY ID
            var categoryDetail = categoryCrud.GetCategoryById(1);

            if (categoryDetail != null)
            {
                Console.WriteLine(
                    $"Category Id: {categoryDetail.CategoryId}, " +
                    $"Category Name: {categoryDetail.CategoryName}, " +
                    $"Description: {categoryDetail.Description}");
            }
            else
            {
                Console.WriteLine("Category Not Found!");
            }

            Console.WriteLine();

            // 3. INSERT CATEGORY
            Category newCategory = new Category();

            Console.Write("Enter Category Name: ");
            newCategory.CategoryName = Console.ReadLine()!;

            Console.Write("Enter Description: ");
            newCategory.Description = Console.ReadLine()!;

            int insertResult = categoryCrud.AddCategory(newCategory);

            if (insertResult > 0)
                Console.WriteLine("Category Inserted Successfully!");
            else
                Console.WriteLine("Category Not Inserted!");

            Console.WriteLine();

            // 4. UPDATE CATEGORY
            Category updateCategory = new Category();

            Console.Write("Enter Category ID to Update: ");
            updateCategory.CategoryId =
                Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter New Category Name: ");
            updateCategory.CategoryName = Console.ReadLine()!;

            Console.Write("Enter New Description: ");
            updateCategory.Description = Console.ReadLine()!;

            int updateResult = categoryCrud.UpdateCategory(updateCategory);

            if (updateResult > 0)
                Console.WriteLine("Category Updated Successfully!");
            else
                Console.WriteLine("Category Not Found!");

            Console.WriteLine();

            // 5. DELETE CATEGORY
            Console.Write("Enter Category ID to Delete: ");

            int categoryId = Convert.ToInt32(Console.ReadLine());

            int deleteResult = categoryCrud.DeleteCategory(categoryId);

            if (deleteResult > 0)
                Console.WriteLine("Category Deleted Successfully!");
            else
                Console.WriteLine("Category Not Found!");*/
            ProductsCRUDOperations productCrud =
              new ProductsCRUDOperations();

            while (true)
            {
                Console.WriteLine("\n===== PRODUCT MANAGEMENT =====");
                Console.WriteLine("1. Display All Products");
                Console.WriteLine("2. Get Product By ID");
                Console.WriteLine("3. Insert Product");
                Console.WriteLine("4. Update Product");
                Console.WriteLine("5. Delete Product");
                Console.WriteLine("6. Exit");

                Console.Write("Enter Your Choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 6)
                {
                    Console.WriteLine("Thank You!");
                    break;
                }

                try
                {
                    switch (choice)
                    {
                        // 1. DISPLAY ALL PRODUCTS
                        case 1:
                            {
                                var products = productCrud.GetAllProducts();

                                foreach (var product in products)
                                {
                                    Console.WriteLine(
                                        $"Product Id: {product.ProductId}, " +
                                        $"Product Name: {product.ProductName}, " +
                                        $"Price: {product.Price}, " +
                                        $"Category Id: {product.CategoryId}, " +
                                        $"Employee Id: {product.EmpId}");
                                }

                                break;
                            }

                            /* // 2. GET PRODUCT BY ID
                             case 2:
                                 {
                                     Console.Write("Enter Product ID: ");

                                     int id = Convert.ToInt32(Console.ReadLine());

                                     var productDetail =
                                         productCrud.GetProductById(id);

                                     if (productDetail != null)
                                     {
                                         Console.WriteLine(
                                             $"Product Id: {productDetail.ProductId}, " +
                                             $"Product Name: {productDetail.ProductName}, " +
                                             $"Price: {productDetail.Price}, " +
                                             $"Category Id: {productDetail.CategoryId}, " +
                                             $"Employee Id: {productDetail.EmpId}");
                                     }
                                     else
                                     {
                                         Console.WriteLine("Product Not Found!");
                                     }

                                     break;
                                 }*/

                            /*   // 3. INSERT PRODUCT
                               case 3:
                                   {
                                       Product product = new Product();

                                       Console.Write("Enter Product Name: ");
                                       product.ProductName = Console.ReadLine()!;

                                       Console.Write("Enter Price: ");
                                       product.Price =
                                           Convert.ToDecimal(Console.ReadLine());

                                       Console.Write("Enter Category ID: ");
                                       product.CategoryId =
                                           Convert.ToInt32(Console.ReadLine());

                                       Console.Write("Enter Employee ID: ");
                                       product.EmpId =
                                           Convert.ToInt32(Console.ReadLine());

                                       int result = productCrud.AddProduct(product);

                                       if (result > 0)
                                           Console.WriteLine("Product Inserted Successfully!");
                                       else
                                           Console.WriteLine("Product Not Inserted!");

                                       break;
                                   }*/

                            /*   // 4. UPDATE PRODUCT
                               case 4:
                                   {
                                       Product product = new Product();

                                       Console.Write("Enter Product ID: ");
                                       product.ProductId =
                                           Convert.ToInt32(Console.ReadLine());

                                       Console.Write("Enter New Product Name: ");
                                       product.ProductName = Console.ReadLine()!;

                                       Console.Write("Enter New Price: ");
                                       product.Price =
                                           Convert.ToDecimal(Console.ReadLine());

                                       Console.Write("Enter New Category ID: ");
                                       product.CategoryId =
                                           Convert.ToInt32(Console.ReadLine());

                                       Console.Write("Enter New Employee ID: ");
                                       product.EmpId =
                                           Convert.ToInt32(Console.ReadLine());

                                       int result = productCrud.UpdateProduct(product);

                                       if (result > 0)
                                           Console.WriteLine("Product Updated Successfully!");
                                       else
                                           Console.WriteLine("Product Not Found!");

                                       break;
                                   }*/

                            /*   // 5. DELETE PRODUCT
                               case 5:
                                   {
                                       Console.Write("Enter Product ID to Delete: ");

                                       int id =
                                           Convert.ToInt32(Console.ReadLine());

                                       int result = productCrud.DeleteProduct(id);

                                       if (result > 0)
                                           Console.WriteLine("Product Deleted Successfully!");
                                       else
                                           Console.WriteLine("Product Not Found!");

                                       break;
                                   }

                               default:
                                   Console.WriteLine("Invalid Choice!");
                                   break;
                            }
                            }*/
                    }
                }

                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
    }

}


