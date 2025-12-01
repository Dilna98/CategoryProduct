using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CategoryProduct
{
    public class StockSchema
    {
        int _SID;
        int _PID;
        int _STOCK;



        public int SID
        {
            get
            {
                return _SID;
            }
            set
            {
                _SID = value;
            }
        }
        public int PID
        {
            get
            {
                return _PID;
            }
            set
            {
                _PID = value;
            }
        }
        public int STOCK
        {
            get
            {
                return _STOCK;
            }
            set
            {
                _STOCK = value;
            }
        }
    }
}