using System;
using System.Windows.Forms;
using QLKyTucXa_BUL_.Implement;
using QLKyTucXa_BUL_.Interface;
using QLKyTucXa_DALE_.DAO.Implement;
using QLKyTucXa_DALE_.Context;
using QLKyTucXa_DALE_.DAO.Interface;

namespace QLKyTucXa
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new frmMain());
        }
    }
}