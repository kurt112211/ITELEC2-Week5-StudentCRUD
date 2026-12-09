using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public class StudentRepository
    {
        private readonly string _connectionString;

        public StudentRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // CREATE
        public bool Add(Student student)
        {
            const string sql = @"
                INSERT INTO Students (FullName, Course, YearLevel)
                VALUES (@FullName, @Course, @YearLevel);";

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = student.FullName;
            cmd.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = student.Course;
            cmd.Parameters.Add("@YearLevel", SqlDbType.Int).Value = student.YearLevel;

            conn.Open();
            int affected = cmd.ExecuteNonQuery();
            return affected == 1;
        }

        // READ
        public List<Student> GetAll()
        {
            var students = new List<Student>();
            const string sql = "SELECT StudentId, FullName, Course, YearLevel FROM Students ORDER BY StudentId;";

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(sql, conn);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                students.Add(new Student
                {
                    StudentId = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Course = reader.GetString(2),
                    YearLevel = reader.GetInt32(3)
                });
            }
            return students;
        }

        // UPDATE (targets one primary key)
        public bool Update(Student student)
        {
            const string sql = @"
                UPDATE Students
                SET FullName = @FullName, Course = @Course, YearLevel = @YearLevel
                WHERE StudentId = @StudentId;";

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = student.FullName;
            cmd.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = student.Course;
            cmd.Parameters.Add("@YearLevel", SqlDbType.Int).Value = student.YearLevel;
            cmd.Parameters.Add("@StudentId", SqlDbType.Int).Value = student.StudentId;

            conn.Open();
            int affected = cmd.ExecuteNonQuery();
            return affected == 1;
        }

        // DELETE (targets one primary key)
        public bool Delete(int studentId)
        {
            const string sql = "DELETE FROM Students WHERE StudentId = @StudentId;";

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;

            conn.Open();
            int affected = cmd.ExecuteNonQuery();
            return affected == 1;
        }
    }
}