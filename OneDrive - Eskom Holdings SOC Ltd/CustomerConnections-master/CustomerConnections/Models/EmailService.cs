using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
namespace CustomerConnections.Models
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void SendEmail(string toEmailAddresses, string copyEmailAddresses, string subject, string body)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DefaultConnection")
                    ?? throw new Exception($"Missing connection string at {"DefaultConnection"}");

                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new InvalidOperationException("The ConnectionString property has not been initialized.");
                }

                using var connection = new SqlConnection(connectionString);
                //using (SqlConnection myConnectionWrite = new SqlConnection(connectionString))
                //{
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("msdb.dbo.sp_send_dbmail", connection)) // Assuming the stored procedure name is msdb.dbo.sp_send_dbmail
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@profile_name", SqlDbType.VarChar).Value = "Main";
                    cmd.Parameters.Add("@recipients", SqlDbType.VarChar).Value = toEmailAddresses;
                    cmd.Parameters.Add("@copy_recipients", SqlDbType.VarChar).Value = copyEmailAddresses;
                    cmd.Parameters.Add("@subject", SqlDbType.VarChar).Value = subject;
                    cmd.Parameters.Add("@body", SqlDbType.VarChar).Value = body;
                    cmd.Parameters.Add("@body_format", SqlDbType.VarChar).Value = "HTML";

                    cmd.ExecuteNonQuery();
                }
                //}
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public void SendEmail(string toEmailAddresses, string copyEmailAddresses, string subject, string body, string attachmentFilePath)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DefaultConnection")
                    ?? throw new Exception($"Missing connection string at {"DefaultConnection"}");

                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new InvalidOperationException("The ConnectionString property has not been initialized.");
                }

                using var connection = new SqlConnection(connectionString);
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("msdb.dbo.sp_send_dbmail", connection)) // Assuming the stored procedure name is msdb.dbo.sp_send_dbmail
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@profile_name", SqlDbType.VarChar).Value = "Main";
                    cmd.Parameters.Add("@recipients", SqlDbType.VarChar).Value = toEmailAddresses;
                    cmd.Parameters.Add("@copy_recipients", SqlDbType.VarChar).Value = copyEmailAddresses;
                    cmd.Parameters.Add("@subject", SqlDbType.VarChar).Value = subject;
                    cmd.Parameters.Add("@body", SqlDbType.VarChar).Value = body;
                    cmd.Parameters.Add("@body_format", SqlDbType.VarChar).Value = "HTML";
                    cmd.Parameters.Add("@file_attachments", SqlDbType.VarChar).Value = attachmentFilePath; // Adding the attachment parameter

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
    }
}
