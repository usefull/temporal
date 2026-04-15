using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace ICD_import_razorPages_core
{
    public class DataTableService
    {
        private readonly DataTable _dt;

        private readonly string _guid;

        private readonly string _name;

        public DataTableService(DataTable dt, string name)
        {
            _dt = dt;
            _guid = Guid.NewGuid().ToString();
            _name = name;
        }

        public string GetGuid()
        {
            return _guid;
        }

        public string GetName()
        {
            return _name;
        }

        public Dictionary<string, string> GetHeaders()
        {
            var r = new Dictionary<string, string>();
            for (int i = 0; i < _dt.Columns.Count; i++)
            {
                r.Add(i.ToString(), _dt.Rows[0][i].ToString());
            }
            return r;
        }

        public int RowCount()
        {
            return _dt.Rows.Count;
        }

        public int ColumnCount()
        {
            return _dt.Columns.Count;
        }

        public int IndexOf(DataRow row)
        {
            return _dt.Rows.IndexOf(row);
        }

        public DataRow getRow(int index)
        {
            return _dt.Rows[index];
        }

        public List<DataRow> GetRowsWithoutHeader()
        {
            var res = new List<DataRow>();
            for(int i = 1; i<_dt.Rows.Count;i++)
                res.Add(_dt.Rows[i]);
            return res;            
        }

    }
}
