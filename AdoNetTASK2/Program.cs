using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

namespace ADONET_TASK
{
    class Program
    {
        static void Main(string[] args)
        {
            var app = new DataAccess();
            app.ShowBooks();

            Console.WriteLine("1 -> Update");
            Console.WriteLine("2 -> Delete");
            Console.WriteLine("3 -> Insert");
            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                app.UpdateCustomMethodBooks();
            }
            else if (choice == "2")
            {
                app.DeleteCustomMethodBooks();
            }
            else if (choice == "3")
            {
                app.InsertCustomMethodBooks();
            }
            else
            {
                Console.WriteLine("Invalid choice");
            }
        }
    }

    class DataAccess
    {
        DbConnection? conn = null;
        DataSet? dataSet = null;
        DbDataAdapter? adapter = null;

        public DataAccess()
        {
            var connectionString =
                "Data Source=PC\\SQLEXPRESS;Initial Catalog=Library;Integrated Security=True;Encrypt=False;";
            conn = new SqlConnection(connectionString);
        }

        public void ShowBooks()
        {
            try
            {
                conn?.Open();

                adapter = new SqlDataAdapter("SELECT * FROM dbo.BooksLibrary", (SqlConnection)conn);
                dataSet = new DataSet();
                adapter.Fill(dataSet, "BooksLibrary");

                Console.WriteLine("\nBooks Table:");
                ShowDataSet(dataSet);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                conn?.Close();
            }
        }

        public void UpdateCustomMethodBooks()
        {
            string selectSQL = "SELECT * FROM dbo.BooksLibrary";
            adapter = new SqlDataAdapter(selectSQL, (SqlConnection)conn);

            dataSet = new DataSet();
            adapter.Fill(dataSet, "myTable");

            Console.WriteLine("\nAvailable columns in Books table:");
            foreach (DataColumn item in dataSet.Tables["myTable"].Columns)
            {
                Console.WriteLine($"{item.ColumnName}");
            }
            Console.WriteLine();

            Console.Write("Enter column: ");
            string columnName = Console.ReadLine();

            var FKColumns = new List<string> { "Id_Themes", "Id_Category", "Id_Author", "Id_Press" };
            if (FKColumns.Contains(columnName))
            {
                Console.WriteLine("This column cannot be updated.");
                return;
            }

            Console.Write("Enter book Id: ");
            int bookId = int.Parse(Console.ReadLine());

            Console.Write("Enter new value: ");
            string newUpdate = Console.ReadLine();

            SqlCommand updateCommand =
                new SqlCommand($"UPDATE dbo.BooksLibrary SET {columnName}=@pValue WHERE Id=@pId", (SqlConnection)conn);

            updateCommand.Parameters.Add(new SqlParameter("@pId", SqlDbType.Int));
            updateCommand.Parameters["@pId"].SourceVersion = DataRowVersion.Original;
            updateCommand.Parameters["@pId"].SourceColumn = "Id";

            updateCommand.Parameters.Add(new SqlParameter("@pValue", SqlDbType.NVarChar));
            updateCommand.Parameters["@pValue"].SourceVersion = DataRowVersion.Current;
            updateCommand.Parameters["@pValue"].SourceColumn = columnName;

            adapter.UpdateCommand = updateCommand;

            DataRow[] rows = dataSet.Tables["myTable"].Select($"Id = {bookId}");
            if (rows.Length > 0)
            {
                rows[0][columnName] = newUpdate;
                adapter.Update(dataSet, "myTable");
                Console.WriteLine("Update successful");

                Console.WriteLine("\nUpdated Books Table:");
                ShowDataSet(dataSet);
            }
            else
            {
                Console.WriteLine("Book not found");
            }
        }

        public void DeleteCustomMethodBooks()
        {
            string selectSQL = "SELECT * FROM dbo.BooksLibrary";
            adapter = new SqlDataAdapter(selectSQL, (SqlConnection)conn);

            dataSet = new DataSet();
            adapter.Fill(dataSet, "myTable");

            Console.Write("Enter book Id to delete: ");
            int bookId = int.Parse(Console.ReadLine());

            DataRow[] rows = dataSet.Tables["myTable"].Select($"Id = {bookId}");
            if (rows.Length == 0)
            {
                Console.WriteLine("Book not found");
                return;
            }

            SqlCommand deleteCommand = new SqlCommand("DELETE FROM dbo.BooksLibrary WHERE Id=@pId", (SqlConnection)conn);
            deleteCommand.Parameters.Add(new SqlParameter("@pId", SqlDbType.Int));
            deleteCommand.Parameters["@pId"].SourceColumn = "Id";
            deleteCommand.Parameters["@pId"].SourceVersion = DataRowVersion.Original;

            adapter.DeleteCommand = deleteCommand;

            try
            {
                rows[0].Delete();
                adapter.Update(dataSet, "myTable");
                Console.WriteLine("Book deleted successfully");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    Console.WriteLine("Cannot delete (foreign key constraint)");
                }
                else
                {
                    Console.WriteLine(ex.Message);
                }
                rows[0].RejectChanges();
            }
        }

        public void InsertCustomMethodBooks()
        {
            string selectSQL = "SELECT * FROM dbo.BooksLibrary";
            adapter = new SqlDataAdapter(selectSQL, (SqlConnection)conn);

            dataSet = new DataSet();
            adapter.Fill(dataSet, "myTable");

            SqlCommand insertCommand =
                new SqlCommand(@"INSERT INTO dbo.BooksLibrary (Name, Pages, YearPress, Id_Themes, Id_Category, Id_Author, Id_Press) 
                                 VALUES (@name, @pages, @year, @theme, @category, @author, @press)",
                               (SqlConnection)conn);

            insertCommand.Parameters.Add("@name", SqlDbType.NVarChar, 100, "Name");
            insertCommand.Parameters.Add("@pages", SqlDbType.Int, 0, "Pages");
            insertCommand.Parameters.Add("@year", SqlDbType.Int, 0, "YearPress");
            insertCommand.Parameters.Add("@theme", SqlDbType.Int, 0, "Id_Themes");
            insertCommand.Parameters.Add("@category", SqlDbType.Int, 0, "Id_Category");
            insertCommand.Parameters.Add("@author", SqlDbType.Int, 0, "Id_Author");
            insertCommand.Parameters.Add("@press", SqlDbType.Int, 0, "Id_Press");

            adapter.InsertCommand = insertCommand;

            // Yeni row əlavə edirik
            DataRow newRow = dataSet.Tables["myTable"].NewRow();

            Console.Write("Enter book name: ");
            newRow["Name"] = Console.ReadLine();

            Console.Write("Enter number of pages: ");
            newRow["Pages"] = int.Parse(Console.ReadLine());

            Console.Write("Enter year of press: ");
            newRow["YearPress"] = int.Parse(Console.ReadLine());

            Console.Write("Enter theme Id: ");
            newRow["Id_Themes"] = int.Parse(Console.ReadLine());

            Console.Write("Enter category Id: ");
            newRow["Id_Category"] = int.Parse(Console.ReadLine());

            Console.Write("Enter author Id: ");
            newRow["Id_Author"] = int.Parse(Console.ReadLine());

            Console.Write("Enter press Id: ");
            newRow["Id_Press"] = int.Parse(Console.ReadLine());

            dataSet.Tables["myTable"].Rows.Add(newRow);

            try
            {
                adapter.Update(dataSet, "myTable");
                Console.WriteLine("Insert successful");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Insert failed: " + ex.Message);
            }
        }

        private void ShowDataSet(DataSet dataSet)
        {
            foreach (DataTable table in dataSet.Tables)
            {
                ShowDataTable(table);
                Console.WriteLine();
            }
        }

        private static void ShowDataTable(DataTable table)
        {
            foreach (DataColumn Dcolumn in table.Columns)
                Console.Write($"{Dcolumn.ColumnName,-15}");

            Console.WriteLine();

            foreach (DataRow Drow in table.Rows)
            {
                foreach (var item in Drow.ItemArray)
                    Console.Write($"{item,-15}");
                Console.WriteLine();
            }
        }
    }
}
