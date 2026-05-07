using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using converter_rupiah.Models;

namespace converter_rupiah
{
    public class DatabaseHelper
    {
        private string connectionString; 

        public DatabaseHelper(string connString)
        {
            connectionString = connString;
        }

        public List<Currency> GetAllCurrencies()
        {
            List<Currency> currencies = new List<Currency>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT id, country, [name], abbreviation FROM Currency ORDER BY abbreviation";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                currencies.Add(new Currency
                                {
                                    Id = (int)reader["id"],
                                    Country = reader["country"].ToString(),
                                    Name = reader["name"].ToString(),
                                    Abbreviation = reader["abbreviation"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching currencies: {ex.Message}");
            }
            return currencies;
        }

        public List<Period> GetAllPeriods()
        {
            List<Period> periods = new List<Period>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT id, [name] FROM [Period] ORDER BY id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                periods.Add(new Period
                                {
                                    Id = (int)reader["id"],
                                    Name = reader["name"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching periods: {ex.Message}");
            }
            return periods;
        }

        public decimal GetExchangeRate(int periodId, int fromCurrencyId, int toCurrencyId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    if (fromCurrencyId == toCurrencyId)
                        return 1m;

                    string query = "SELECT rate FROM USDExchangeRate WHERE period_id = @periodId AND currency_id = @currencyId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@periodId", periodId);
                        cmd.Parameters.AddWithValue("@currencyId", toCurrencyId);
                        object resultTo = cmd.ExecuteScalar();
                        if (resultTo == null)
                            throw new Exception($"Exchange rate not found");

                        decimal toCurrencyRate = Convert.ToDecimal(resultTo);
                        cmd.CommandText = "SELECT rate FROM USDExchangeRate WHERE period_id = @periodId AND currency_id = @fromCurrencyId";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@periodId", periodId);
                        cmd.Parameters.AddWithValue("@fromCurrencyId", fromCurrencyId);
                        object resultFrom = cmd.ExecuteScalar();
                        if (resultFrom == null)
                            throw new Exception($"Exchange rate not found");

                        decimal fromCurrencyRate = Convert.ToDecimal(resultFrom);
                        if (fromCurrencyRate == 0)
                            throw new Exception("Invalid exchange rate");

                        return Math.Round(toCurrencyRate / fromCurrencyRate, 10);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }

        public bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    System.Diagnostics.Debug.WriteLine("✓ Database connection successful!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error details untuk debugging
                System.Diagnostics.Debug.WriteLine($"✗ Connection failed: {ex.GetType().Name}");
                System.Diagnostics.Debug.WriteLine($"  Message: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"  Connection String: {connectionString}");
                return false;
            }
        }
    }
}
