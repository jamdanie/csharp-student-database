/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Change History
// Date         Developer   Description
// 02/05/26     JADANIE     Created application entry point (Main) for StudentDB
// 02/10/26     JADANIE     Added _DEBUG_MODE_ constant to optionally enable debug/test entry logic
// 02/12/26     JADANIE     Added/cleaned documentation comments and removed unnecessary using directives
// 02/26/26     JADANIE     Finalized Program.cs to hand control to DbApp for CRUD + persistence workflows
/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
using System;

namespace StudentDB
{
    internal class Program
    {
        /// <summary>
        /// Application entry point. Hands control to DbApp, which owns CRUD workflows and persistence.
        /// </summary>
        public const bool _DEBUG_MODE_ = false;

        static void Main(string[] args)
        {
            DbApp db = new DbApp();  // there will only ever be one of these 
            db.GoDatabase();
        }
    }
}