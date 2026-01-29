using Microsoft.Data.SqlClient;
using MvcCoreCrudDepartamentosAdo.Models;
using System.Data;

namespace MvcCoreCrudDepartamentosAdo.Repositories
{
    public class RepositoryDepartamento
    {
        private SqlConnection cn;
        private SqlCommand com;
        private SqlDataReader reader;

        public RepositoryDepartamento()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            string sql = "select * from DEPT";
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            List<Departamento> departamentos = new List<Departamento>();
            while (await this.reader.ReadAsync())
            {
                Departamento dept = new Departamento();
                dept.Dept_no = int.Parse(this.reader["DEPT_NO"].ToString());
                dept.Dnombre = this.reader["DNOMBRE"].ToString();
                dept.Loc = this.reader["LOC"].ToString();
                departamentos.Add(dept);
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return departamentos;
        }

        public async Task<Departamento> FindDepartamentoAsync(int dept_no)
        {
            string sql = "select * from DEPT where DEPT_NO=@DEPT_NO";
            this.com.Parameters.AddWithValue("@DEPT_NO", dept_no);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            Departamento dept = new Departamento();
            await this.reader.ReadAsync();
            dept.Dept_no = int.Parse(this.reader["DEPT_NO"].ToString());
            dept.Dnombre = this.reader["DNOMBRE"].ToString();
            dept.Loc = this.reader["LOC"].ToString();
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
            return dept;
        }

        public async Task InsertDepartamentoAsync(int dept_no, string dnombre, string loc)
        {
            string sql = "insert into DEPT (DEPT_NO, DNOMBRE, LOC) values (@DEPT_NO, @DNOMBRE, @LOC)";
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            this.com.Parameters.Clear();
            this.com.Parameters.AddWithValue("@DEPT_NO", dept_no);
            this.com.Parameters.AddWithValue("@DNOMBRE", dnombre);
            this.com.Parameters.AddWithValue("@LOC", loc);
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }

        public async Task UpdateDepartamentoAsync(int dept_no, string dnombre, string loc)
        {
            string sql = "update DEPT set DNOMBRE=@DNOMBRE, LOC=@LOC where DEPT_NO=@DEPT_NO";
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            this.com.Parameters.Clear();
            this.com.Parameters.AddWithValue("@DEPT_NO", dept_no);
            this.com.Parameters.AddWithValue("@DNOMBRE", dnombre);
            this.com.Parameters.AddWithValue("@LOC", loc);
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }

        public async Task DeleteDepartamentoAsync(int dept_no)
        {
            string sql = "delete from DEPT where DEPT_NO=@DEPT_NO";
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            this.com.Parameters.Clear();
            this.com.Parameters.AddWithValue("@DEPT_NO", dept_no);
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }
    }
}
