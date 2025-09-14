using System;
using System.IO;
using System.Collections.Generic;
using System.Data;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Data.SqlClient;
namespace CustomerConnections.Data
{
    public static class General_Static_Routines
    {
        public static int DaysLeft(DateOnly startDate, DateOnly endDate, bool excludeWeekends, List<DateTime> excludeDates)
        {
            int count = 0;
            for (DateOnly index = startDate; index <= endDate; index = index.AddDays(1))
            {
                if (excludeWeekends && index.DayOfWeek != DayOfWeek.Sunday && index.DayOfWeek != DayOfWeek.Saturday)
                {
                    bool excluded = false;
                    for (int i = 0; i < excludeDates.Count; i++)
                    {
                        if (index.CompareTo(DateOnly.FromDateTime(excludeDates[i])) == 0)
                        {
                            excluded = true;
                            break;
                        }
                    }

                    if (!excluded)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        public static string GetUsername(AuthenticationStateProvider authenticationStateProvider)
        {
            var authenticationState = authenticationStateProvider.GetAuthenticationStateAsync().Result;
            var user = authenticationState.User;

            // Get the username from the ClaimsPrincipal
            string Username = user.Identity?.Name ?? "Unknown User";
            Username = Username.Substring(Username.LastIndexOf("\\") + 1);

            return Username;
        }

        public static string formatText(string text)
        {
            string output = text.Replace("'", "");
            output = output.Replace("(", "");
            output = output.Replace(")", "");
            output = output.Replace("/", "");
            output = output.Replace("\\", "\\\\");
            output = output.Replace(":-", "-");
            output = output.Replace("\n\r", " ");
            output = output.Replace("-", "/");

            return output;
        }

        public static string formatSqlDecimal(string text)
        {
            string output = text.Replace(",", ".");

            return output;
        }

        public static string formatDecimal(string text)
        {
            string output = text.Replace(".", ",");

            return output;
        }
        public static string CopyFile(string sourceFilePath, string destinationDirectory)
        {
            string destinationFilePath = Path.Combine(destinationDirectory, Path.GetFileName(sourceFilePath));

            try
            {
                // Ensure the destination directory exists
                if (!Directory.Exists(destinationDirectory))
                {
                    Directory.CreateDirectory(destinationDirectory);
                }

                // Copy the file
                File.Copy(sourceFilePath, destinationFilePath, overwrite: true);
                return $"File copied from {sourceFilePath} to {destinationFilePath}";
            }
            catch (IOException ioEx)
            {
                return $"An IO exception occurred: {ioEx.Message}";
            }
            catch (Exception ex)
            {
                return $"An exception occurred: {ex.Message}";
            }
        }
    }
}
