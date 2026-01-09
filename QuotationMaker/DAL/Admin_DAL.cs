using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data;
using QuotationMaker.Models;

namespace QuotationMaker.DAL
{
    public class Admin_DAL
    {
        private readonly string _connectionString;

        public Admin_DAL(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("QuotationMaker");
        }

        #region "Requestor List
        public List<RequestorList> GetRequestorList()
        {
            List<RequestorList> list = new List<RequestorList>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("spr_GetReqList", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new RequestorList
                    {
                        requestor = dr.GetString(dr.GetOrdinal("Requestor")),
                        dept = dr.GetString(dr.GetOrdinal("Department")),
                        localnum = dr.GetInt32(dr.GetOrdinal("LocalNo"))
                    });
                }
            }
            return list;
        }
        #endregion

        #region "Insert Requestor"
        public bool AddRequestor(string requestor, string department, string localNo)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("spr_AddRequestor", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Requestor", requestor);
                cmd.Parameters.AddWithValue("@Department", department);
                cmd.Parameters.AddWithValue("@LocalNo", localNo);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        #endregion

        #region "Delete Requestor"
        public bool DeleteRequestor(string requestor, string department, string localNo)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("spr_DeleteRequestor", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Requestor", requestor);
                cmd.Parameters.AddWithValue("@Department", department);
                cmd.Parameters.AddWithValue("@LocalNo", localNo);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }


        #endregion


        #region "Item List"
        public List<ItemList> GetItemList()
        {
            List<ItemList> list = new List<ItemList>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("spr_GetItemList", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new ItemList
                    {
                        item = dr.IsDBNull(dr.GetOrdinal("Item"))
                                ? string.Empty
                                : dr.GetString(dr.GetOrdinal("Item")),

                        rate = dr.IsDBNull(dr.GetOrdinal("Rate"))
                                ? 0
                                : dr.GetDecimal(dr.GetOrdinal("Rate"))
                    });
                }
            }
            return list;
        }

        #endregion

        #region "Insert Item"
        public bool AddItem(string item, string rate)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("spr_AddItem", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // FIX: convert string rate to decimal
                decimal rateValue = Convert.ToDecimal(rate.Replace(",", ""));

                cmd.Parameters.AddWithValue("@Item", item);
                cmd.Parameters.AddWithValue("@Rate", rateValue); // now decimal ✔

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        #endregion

        #region "Delete Item"
        public bool DeleteItem(string item, string rate)
        {
            decimal parsedRate;

            if (!decimal.TryParse(rate.Replace(",", ""), out parsedRate))
                throw new Exception("Invalid rate format");

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("spr_DeleteItem", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Item", SqlDbType.NVarChar).Value = item;
                cmd.Parameters.Add("@Rate", SqlDbType.Decimal).Value = parsedRate;

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        #endregion


        #region "Labor List"
        public List<LaborList> GetLaborList()
        {
            List<LaborList> list = new List<LaborList>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("spr_GetLaborList", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new LaborList
                    {
                        labor = dr.IsDBNull(dr.GetOrdinal("Labor"))
                                ? string.Empty
                                : dr.GetString(dr.GetOrdinal("Labor")),

                        rate = dr.IsDBNull(dr.GetOrdinal("Rate"))
                                ? 0
                                : dr.GetDecimal(dr.GetOrdinal("Rate"))
                    });
                }
            }
            return list;
        }
        #endregion

        #region "Insert Labor"
        public bool AddLabor(string labor, string rate)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("spr_AddLabor", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                decimal rateValue = Convert.ToDecimal(rate.Replace(",", ""));

                cmd.Parameters.AddWithValue("@Labor", labor);
                cmd.Parameters.AddWithValue("@Rate", rateValue);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        #endregion

        #region "Delete Labor"
        public bool DeleteLabor(string labor, string rate)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("spr_DeleteLabor", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                decimal rateValue = Convert.ToDecimal(rate.Replace(",", ""));

                cmd.Parameters.AddWithValue("@Labor", labor);
                cmd.Parameters.AddWithValue("@Rate", rateValue);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }
        #endregion
    }
}
