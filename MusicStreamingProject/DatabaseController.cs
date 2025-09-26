using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicStreamingProject
{
    internal class DatabaseController
    {
        public int CreatePlaylist(string playlistName)
        {
            string sqlConnectionString = "Server=localhost\\SQLEXPRESS;Database=MusicStreamingProject;Trusted_Connection=True; TrustServerCertificate=True;";
            SqlConnection sqlConnection = new SqlConnection(sqlConnectionString);
            sqlConnection.Open();

            string writerQuery = "INSERT INTO Playlist (Name) VALUES (@Name); SELECT SCOPE_IDENTITY()";
            SqlCommand cmd = new SqlCommand(writerQuery, sqlConnection);
            cmd.Parameters.AddWithValue("@Name", playlistName);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void DeletePlaylist(int playlistId)
        {
            string sqlConnectionString = "Server=localhost\\SQLEXPRESS;Database=MusicStreamingProject;Trusted_Connection=True; TrustServerCertificate=True;";
            SqlConnection sqlConnection = new SqlConnection(sqlConnectionString);
            sqlConnection.Open();

            string deleteQuery = "DELETE FROM Playlist WHERE PlaylistId = @PlaylistId";
            SqlCommand cmd = new SqlCommand(deleteQuery, sqlConnection);
            cmd.Parameters.AddWithValue("@PlaylistId", playlistId);
            cmd.ExecuteNonQuery();
        }

        public void AddTrackToPlaylist(int playlistId, int trackId)
        {
            string sqlConnectionString = "Server=localhost\\SQLEXPRESS;Database=MusicStreamingProject;Trusted_Connection=True; TrustServerCertificate=True;";
            SqlConnection sqlConnection = new SqlConnection(sqlConnectionString);
            sqlConnection.Open();

            string writerQuery = "INSERT INTO TrackPlaylist (PlaylistId, TrackId) VALUES (@PlaylistId, @TrackId)";
            SqlCommand cmd = new SqlCommand(writerQuery, sqlConnection);
            cmd.Parameters.AddWithValue("@PlaylistId", playlistId);
            cmd.Parameters.AddWithValue("@TrackId", trackId);
            cmd.ExecuteNonQuery();
        }

        public void RemoveTrackFromPlaylist(int playlistId, int trackId)
        {
            string sqlConnectionString = "Server=localhost\\SQLEXPRESS;Database=MusicStreamingProject;Trusted_Connection=True; TrustServerCertificate=True;";
            SqlConnection sqlConnection = new SqlConnection(sqlConnectionString);
            sqlConnection.Open();


            string deleteQuery = "DELETE FROM TrackPlaylist WHERE TrackId = @TrackId AND PlaylistId = @PlaylistId";
            SqlCommand cmd = new SqlCommand(deleteQuery, sqlConnection);
            cmd.Parameters.AddWithValue("@TrackId", trackId);
            cmd.Parameters.AddWithValue("@PlaylistId", playlistId);
            cmd.ExecuteNonQuery();
        }
    }
}
