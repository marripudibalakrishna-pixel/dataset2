using System;
using System.Data;
using System.Data.SqlClient;

namespace dataset2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataSet ds1 = new DataSet();
            DataTable dt1 = new DataTable() {  TableName="emp details"} ;
                DataTable dt2 = new DataTable() {TableName= "product details"};
                
            DataColumn column1 = new DataColumn() { ColumnName="empid",DataType=typeof(int)};
            DataColumn column2 = new DataColumn() {ColumnName="empname",DataType = typeof(string)};
            DataColumn column3 = new DataColumn() { ColumnName = "productid", DataType = typeof(int) };
            DataColumn column4 = new DataColumn() { ColumnName = "productname", DataType = typeof(string) };



            dt1.Columns.Add(column1);
            dt1.Columns.Add(column2);
            dt2.Columns.Add(column3);
            dt2.Columns.Add(column4);



            DataRow dr1 = dt1.NewRow();
            DataRow dr2 = dt1.NewRow();
            DataRow dr3 = dt2.NewRow();
            DataRow dr4 = dt2.NewRow();


            dt1.Rows.Add(dr1);
            dt1.Rows.Add(dr2);
            dt2.Rows.Add(dr3);
            dt2.Rows.Add(dr4);

            ds1.Tables.Add(dt1);
            ds1.Tables.Add(dt2);

            dt1.Rows[0]["empid"] = 101;
            dt1.Rows[0]["empname"] = "hari";
            dt1.Rows[1]["empid"] = 102;
            dt1.Rows[1]["empname"] = "Bala";

            dt2.Rows[0]["productid"] = 1001;
            dt2.Rows[0]["productname"] = "laptop";

            Console.WriteLine(dt1.TableName);
            Console.WriteLine(dt1.Rows[0]["empid"]);
            Console.WriteLine(dt1.Rows[0]["empname"]);


            Console.WriteLine(dt2.TableName);
            Console.WriteLine(dt2.Rows[0]["productid"]);

             for (int i = 0; i < dt2.Rows.Count; i++)
            {
                Console.WriteLine(dt2.Rows[i]["ProductID"] + ", " + dt2.Rows[i]["ProductName"] );
            }
             //--
                foreach (DataRow row in dt1.Rows)
            {
                Console.WriteLine(row["empid"] + ", " + row["empname"]);
            }


        }
            }
}
