using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Data.Odbc;
using System.Threading;
using System.Diagnostics;
using System.ComponentModel.DataAnnotations;    // added on 26/05/2020
using System.IO;    // added on 02/07/2020

namespace MedToMedTranslator
{
    public partial class TransForm : Form
    {
        //getters definition:
        #region _INTERFACE_PARAMETERS
        private string SrcDataSource { get; set; }
        private string TgtDataSource { get; set; }
        private string TgtIniCatalog { get; set; }
        private string SrcConnectionString { get; set; }
        private string DocTargetDirectory { get; set; }
        private string DocSourceDirectory { get; set; }
        internal protected static bool SplitLibrary { get; set; }
        #endregion _INTERFACE_PARAMETERS

        #region _FILES_TRANSFER_DATA_PARAMETERS
        private string SrcFileName { get; set; }
        private string SrcDirName { get; set; }
        private string TgtFileName { get; set; }
        private string TgtSubFolderName { get; set; }
        private string FileMark { get; set; }
        #endregion _FILES_TRANSFER_DATA_PARAMETERS
        //end getters definition

        //constants definition:
        private const char DOT = '.';
        private const char COMMA = ',';
        private const char SEMICOLON = ';';
        private const int LB_ERR = -1;
        //end constants definition

        public TransForm()
        {
            InitializeComponent();
            SrcDataSource = DataLayer.DEFAULT_DATA_SOURCE;
            txtSrcDataSource.Text = SrcDataSource;
            DataLayer.GetPresets();
            InitializeInputParameters();
        }

        private void txtTgtDataSource_TextChanged(object sender, EventArgs e)
        {
            lblTgtDataSourceError.Visible = string.IsNullOrEmpty(((TextBox)sender).Text);
        }

        private void txtTgtCatalog_TextChanged(object sender, EventArgs e)
        {
            lblTgtCatalogError.Visible = string.IsNullOrEmpty(((TextBox)sender).Text);
        }

        private void txtSrcDataSource_TextChanged(object sender, EventArgs e)
        {
            lblSrcDataSourceError.Visible = string.IsNullOrEmpty(((TextBox)sender).Text);
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            SrcDataSource = txtSrcDataSource.Text.Trim();
            TgtDataSource = txtTgtDataSource.Text.Trim();
            TgtIniCatalog = txtTgtCatalog.Text.Trim();

            DocTargetDirectory = txtDestinationDirectory.Text.Trim();
            DocTargetDirectory = Path.Combine(DocTargetDirectory, DataLayer.GENERAL_DOC_DIRECTORY); // added on 07/11/2021
            DocSourceDirectory = txtSourceDirectory.Text.Trim();
            if (!CheckDocumentDirectories())
                return;
            SrcConnectionString = string.Format(DataLayer.SOURCE_CONNECTION_STRING_FORMAT, SrcDataSource);

            if (Debugger.IsAttached)
            {
                bool status = DoDataTransfer();
            }
            else
            {
                Thread thread = new Thread(DataTransfer);
                thread.Start();
            }
        }

        private bool CheckDocumentDirectories()
        {
            if (string.IsNullOrEmpty(DocTargetDirectory) || string.IsNullOrEmpty(DocSourceDirectory))
            {
                MessageBox.Show("One or both document directories are not defined", "DATA ERROR");
                return false;
            }

            return true;
        }

        private void DataTransfer()
        {
            DoDataTransfer();
        }

        private bool DoDataTransfer()
        {
            // Open databases
            bool status = true, exist = false;
            txtStatus.Text = "Establishing and opening connection to Databases...";
            UpdateStatusMonitor();
            string errorMsg, exception = null, innerException = null,
                fields = DataLayer.GetParametersSet(),
                PrevFileMark = string.Empty;
            string[] fields_array = fields.Split(',');
            int records = 0, rows = 0;
            // Read Data
            if (!CheckFileTransferTemporaryTable(ref exist) || !exist)
            {
                // block added on 02/11/2021 : ///////               
                txtStatus.Text = errorMsg = string.Format("Files Table \"{0}\" does not exist in the current DataBase", DataLayer.TMP_FILE_TRANSFER_TABLE);
                UpdateStatusMonitor();
                //MessageBox.Show(errorMsg, DataLayer.FILE_TRANSFER_ERROR);
                DataLayer.Update_Error_File(errorMsg);
                // end block added on 02/11/2021 /////
                return false;
            }

            DataLayer.SetTime("");  // added on 02/11/2021

            using (OdbcConnection conn = GetOpenedOdbcConnection(SrcConnectionString))
            {
                if (!Authentication(conn))
                {
                    CloseConnection(conn);
                    return false;
                }
                using (OdbcCommand cmdSrc = new OdbcCommand())
                {
                    cmdSrc.CommandType = CommandType.Text;
                    cmdSrc.Connection = conn;
                    cmdSrc.CommandText = string.Format(DataLayer.GENERIC_SOURCE_SELECTION,
                        DataLayer.ASTERISK,
                        DataLayer.TMP_FILE_TRANSFER_TABLE,
                        DataLayer.ORDER_BY,
                        DataLayer.TEMP_TABLE_RECORDS_ORDER
                        );

                    try
                    {
                        using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                        {
                            if (reader.HasRows && !reader.IsClosed)
                            {
                                records = reader.RecordsAffected;

                                while (reader.Read())
                                {
                                    for (int index = 0; index < fields_array.Length; index++)
                                    {
                                        switch (fields_array[index])
                                        {
                                            // src_file_name, src_dir_name, tgt_file_name, tgt_subfolder_name, file_mark
                                            case "src_file_name":
                                                SrcFileName = reader[fields_array[index]].ToString();
                                                break;
                                            case "src_dir_name":
                                                SrcDirName = reader[fields_array[index]].ToString();
                                                break;
                                            case "tgt_file_name":
                                                TgtFileName = reader[fields_array[index]].ToString();
                                                break;
                                            case "tgt_subfolder_name":
                                                TgtSubFolderName = reader[fields_array[index]].ToString();
                                                break;
                                            case "file_mark":
                                                FileMark = reader[fields_array[index]].ToString();
                                                break;
                                        } // end switch
                                    } // end loop for
                                    // HERE INSERT FILE TRANSFERING:
                                    if (!DocFileTransfer.TransferFile(SrcFileName, SrcDirName, TgtFileName, Path.Combine(DocTargetDirectory, TgtSubFolderName)))
                                    {
                                        // WRITE TO ERROR LOG
                                    }
                                    if (FileMark != PrevFileMark || rows % 1000 == 0)
                                    {
                                        txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, GetFileType(FileMark), rows + 1, records);
                                        UpdateStatusMonitor();
                                    }
                                    rows++;
                                    PrevFileMark = FileMark;
                                } // end loop while by reader
                            } // end if by reader
                        } // end using reader
                    } // end try block
                    catch (OdbcException ex)
                    {
                        exception = ex.Message;
                        innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                    }
                    catch (InvalidCastException ex)
                    {
                        exception = ex.Message;
                        innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                    }
                    catch (Win32Exception ex)
                    {
                        exception = ex.Message;
                        innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                    }
                    catch (IndexOutOfRangeException ex)
                    {
                        exception = ex.Message;
                        innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                    }
                    catch (Exception ex)
                    {
                        exception = ex.Message;
                        innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                    }
                    finally
                    {
                        if (!string.IsNullOrEmpty(exception))
                        {
                            errorMsg = DataLayer.GetErrorMessage(SrcFileName, exception, innerException, rows);
                            MessageBox.Show(errorMsg, DataLayer.FILE_TRANSFER_ERROR);
                            DataLayer.Update_Error_File(errorMsg);
                            status = false;
                        }
                    } // end catch block
                } // end using command
                status = DeleteRecordsAndTable(conn);
                CloseConnection(conn);
            } // end using connection
            // condition added on 02/11/2021 : ///////
            if (status)
            {
                txtStatus.Text = DataLayer.PROCESS_FINISHED_MESSAGE;
                UpdateStatusMonitor();
            }
            // end condition added on 02/11/2021 /////
            DataLayer.SetTime("", 1);  // added on 02/11/2021

            return status;
        }

        private OdbcConnection GetOpenedOdbcConnection(string connString, bool alterConnection = false)
        {
            OdbcConnection conn = null;
            string exception = null, innerException = null, errorMsg;

            try
            {
                conn = new OdbcConnection(connString);
                if (conn != null)
                {
                    conn.Open();
                }
            }
            catch (OdbcException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (Exception ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            finally
            {
                if (!string.IsNullOrEmpty(exception))
                {
                    errorMsg = DataLayer.GetErrorMessage("Open Connection to Source Database", exception, innerException);
                    if (!alterConnection)   // CONDITION ADDED ON DEMAND OF SHAHAR ON 31/08/2021
                        MessageBox.Show(errorMsg, "TRANSFER ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    CloseConnection(conn);
                }
            }

            return conn;
        }

        private void CloseConnection(SqlConnection conn)
        {
            if (conn != null)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                conn.Dispose();
                conn = null;
            }
        }

        private void CloseConnection(OdbcConnection conn)
        {
            if (conn != null)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                conn.Dispose();
                conn = null;
            }
        }

        private void UpdateStatusMonitor()
        {
            txtStatus.Refresh();
            txtStatus.Invalidate();
            Refresh();
            Invalidate();
            Application.DoEvents();
        }

        private void txtSourceDirectory_TextChanged(object sender, EventArgs e)
        {
            lblSourceDirectoryError.Visible = string.IsNullOrEmpty(((TextBox)sender).Text);
        }

        private void txtDestinationDirectory_TextChanged(object sender, EventArgs e)
        {
            lblDestinationDirError.Visible = string.IsNullOrEmpty(((TextBox)sender).Text);
        }

        private void btnDestinationDirectory_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dirDialog = new FolderBrowserDialog())
            {
                dirDialog.Description = "Select destination directory for files transfering";
                dirDialog.ShowNewFolderButton = false;
                if (dirDialog.ShowDialog() == DialogResult.OK)
                {
                    if (!string.IsNullOrEmpty(dirDialog.SelectedPath))
                        txtDestinationDirectory.Text = dirDialog.SelectedPath;
                }
            }
        }

        private void btnSourceDirectory_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dirDialog = new FolderBrowserDialog())
            {
                dirDialog.Description = "Select source directory for files transfering";
                dirDialog.ShowNewFolderButton = false;
                if (dirDialog.ShowDialog() == DialogResult.OK)
                {
                    if (!string.IsNullOrEmpty(dirDialog.SelectedPath))
                        txtSourceDirectory.Text = dirDialog.SelectedPath;
                }
            }
        }
        
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtSrcDataSource_Leave(object sender, EventArgs e)
        {
            SrcDataSource = txtSrcDataSource.Text;
            InitializeInputParameters();
        }

        #region _OPERATIONS
        private bool InitializeInputParameters()
        {
            bool status = true;
            SrcConnectionString = string.Format(DataLayer.SOURCE_CONNECTION_STRING_FORMAT, SrcDataSource);
            OdbcConnection conn = GetOpenedOdbcConnection(SrcConnectionString);
            if (conn != null && conn.State == ConnectionState.Open)
            {
                txtSrcCatalog.Text = conn.DataSource;
                //if (!Authentication(conn))
                //    return false;

                for (int index = 0; index < DataLayer.FILES_TRANSFER_PARAMETERS.Length; index++)
                {
                    string par_name = DataLayer.FILES_TRANSFER_PARAMETERS[index];
                    string par_val = GetParameter(par_name, conn);
                    if (par_val != string.Empty) // corrected on 10/07/2022
                    {
                        switch (index)
                        {
                            case 0: // "src_doc_file_library"
                                DocSourceDirectory = par_val ?? Presets.SourceDocDirectory;
                                txtSourceDirectory.Text = DocSourceDirectory;
                                break;
                            case 1: // "tgt_doc_file_library"
                                DocTargetDirectory = par_val ?? Presets.TargetDocDirectory;
                                txtDestinationDirectory.Text = DocTargetDirectory;
                                break;
                            case 2: // "tgt_sql_data_source"
                                TgtDataSource = par_val ?? Presets.TargetServer;
                                txtTgtDataSource.Text = TgtDataSource;
                                break;
                            case 3: // "tgt_sql_server_name"
                                TgtIniCatalog = par_val ?? Presets.TargetCatalog;
                                txtTgtCatalog.Text = TgtIniCatalog;
                                break;
                            case 4: // "src_split_library"
                                SplitLibrary = !string.IsNullOrEmpty(par_val) ?
                                    ((par_val.ToLower() == "true") ? true : false) :
                                    Presets.SplitLibrary;

                                txtSplitLibrary.Text = (SplitLibrary) ? "YES" : "NO";
                                break;
                        }
                    }
                }
            }
            CloseConnection(conn);

            return status;
        }

        private string GetParameter(string par_name, OdbcConnection conn)
        {
            string par_val = null, errorMsg, exception = null, innerException = null;
            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType  = CommandType.Text;
                cmdSrc.Connection   = conn;
                cmdSrc.CommandText  = DataLayer.SELECT_GENERIC_PARAMETER_QUERY;

                if (cmdSrc.Parameters.Count > 0)
                    cmdSrc.Parameters.Clear();

                cmdSrc.Parameters.AddWithValue("par_name", par_name as object);

                try
                {
                    par_val = cmdSrc.ExecuteScalar().ToString();
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                finally
                {
                    if (!string.IsNullOrEmpty(exception))
                    {
                        errorMsg = DataLayer.GetErrorMessage(string.Format("Check parameter '{0}' presence in t_parameter table", par_name),
                            exception, innerException);
                        //MessageBox.Show(errorMsg, "DATABASE CHECK ERROR");    // commented on 10/07/2022
                        DataLayer.Update_Error_File(errorMsg);
                        par_val = null;
                    }
                }
            }

            return par_val;
        }

        private string GetFileType(string FileMark)
        {
            string fileType = string.Empty;
            switch (FileMark)
            {
                case DataLayer.REFER_DOC:
                    fileType = "Reference";
                    break;
                case DataLayer.OBLIG_DOC:
                    fileType = "Obligation";
                    break;
                case DataLayer.PICFORM:
                    fileType = "Picture";
                    break;
                case DataLayer.SCANFORM:
                    fileType = "Scanned document";
                    break;
            }


            return fileType;
        }

        private bool DeleteRecordsAndTable(OdbcConnection conn)
        {
            bool status = true;
            string errorMsg, exception = null, innerException = null;

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType  = CommandType.Text;
                cmdSrc.Connection   = conn;
                cmdSrc.CommandText  = string.Format(DataLayer.GENERIC_DELETE_RECORDS_QUERY,
                    DataLayer.TMP_FILE_TRANSFER_TABLE);

                try
                {
                    int result = cmdSrc.ExecuteNonQuery();
                    if (result != LB_ERR)
                    {
                        cmdSrc.CommandText = string.Format(DataLayer.GENERIC_DROP_TABLE_QUERY,
                            DataLayer.TMP_FILE_TRANSFER_TABLE);
                        result = cmdSrc.ExecuteNonQuery();
                    }
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                finally
                {
                    if (!string.IsNullOrEmpty(exception))
                    {
                        errorMsg = DataLayer.GetErrorMessage(string.Format("Temporary file transfer table '{0}' removal", DataLayer.TMP_FILE_TRANSFER_TABLE),
                            exception, innerException);
                        MessageBox.Show(errorMsg, "DATABASE CHECK ERROR");
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                }
            }

            return status;
        }

        private bool Authentication(OdbcConnection connection)
        {
            bool status = true;
            string exception = null, innerException = null, errorMsg;

            if (connection != null && connection.State == ConnectionState.Open)
            {
                try
                {
                    using (OdbcCommand cmd = new OdbcCommand(DataLayer.SOURCE_DB_AUTHENTICATION_QRY, connection))
                    {
                        int ret = cmd.ExecuteNonQuery();
                    }
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                finally
                {
                    if (!string.IsNullOrEmpty(exception))
                    {
                        errorMsg = DataLayer.GetErrorMessage("Check Database Authentication", exception, innerException);
                        MessageBox.Show(errorMsg, "DATABASE UPDATE ERROR");
                        DataLayer.Update_Error_File(errorMsg);
                    }
                }
            }

            return status;
        }

        private bool CheckFileTransferTemporaryTable(ref bool exist, string tableName = DataLayer.TMP_FILE_TRANSFER_TABLE)
        {
            bool status = true;
            string exception = null, innerException = null, errorMsg;

            try
            {
                using (OdbcConnection conn = GetOpenedOdbcConnection(SrcConnectionString))
                {
                    if (conn != null && conn.State == ConnectionState.Open)
                    {
                        using (OdbcCommand cmd = new OdbcCommand())
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Connection = conn;
                            cmd.CommandText = string.Format(DataLayer.CHECK_TEMP_TABLE_QUERY, tableName);

                            exist = int.Parse(cmd.ExecuteScalar().ToString()) != 0;
                        }
                        CloseConnection(conn);
                    }
                }
            }
            catch (OdbcException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (Exception ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            finally
            {
                if (!string.IsNullOrEmpty(exception))
                {
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Check of temporary table '{0}' exsistance ", tableName),
                        exception, innerException);
                    MessageBox.Show(errorMsg, "DATABASE CHECK ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    status = false;
                }
            }

            return status;
        }

        #endregion _OPERATIONS
    }
}
