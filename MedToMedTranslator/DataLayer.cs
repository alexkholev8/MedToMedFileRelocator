using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Globalization;

namespace MedToMedTranslator
{
    class DataLayer
    {
        // constants definition:
        internal protected static readonly string SELECT_GENERIC_PARAMETER_QUERY    = "SELECT par_val FROM Creator.t_parameter WHERE par_group = 'system' and par_owner = 'global' and par_name = :par_name";
        internal protected static readonly string TARGET_CONNECTION_STRING_FORMAT   = @"data source={0};initial catalog={1};persist security info=True; user id={2};password={3}; MultipleActiveResultSets=True";  // ;Connection Timeout=30 ;App=EntityFramework
        internal protected static readonly string SOURCE_CONNECTION_STRING_FORMAT   = @"DSN={0};Automatic_Timestamp=ON;SuppressWarnings=YES";
        internal protected static readonly string SRCALT_CONNECTION_STRING_FORMAT   = @"DSN={0};SuppressWarnings=YES',ConnectOption='SQL_DRIVER_CONNECT,SQL_DRIVER_NOPROMPT'";
        internal protected static readonly string TEMP_TAB_FILE_TRANSFER_FIELDS     = @"src_file_name, src_dir_name, tgt_file_name, tgt_subfolder_name, file_mark";
        
        internal protected static readonly string SOURCE_DB_AUTHENTICATION_QRY  = "SET TEMPORARY OPTION CONNECTION_AUTHENTICATION='Company=RR Systems;Application=Medical;Signature=000fa55157edb8e14d818eb4fe3db41447146f1571g39f4655dbd367a13689ceda04c5a1af8771cdd54'";
        internal protected static readonly string GENERIC_DELETE_RECORDS_QUERY  = "DELETE FROM Creator.{0}";
        internal protected static readonly string[] FILES_TRANSFER_PARAMETERS   = {
            "src_doc_file_library",
            "tgt_doc_file_library",
            "tgt_sql_data_source",
            "tgt_sql_server_name",
            "src_split_library"
        };

        internal protected static readonly string CHECK_TEMP_TABLE_QUERY    = "SELECT COUNT(*) FROM SYSOBJECTS WHERE name = '{0}' and type = 'U'";
        internal protected static readonly string GENERIC_DROP_TABLE_QUERY  = "DROP TABLE Creator.{0}";
        internal protected static readonly string GENERIC_SOURCE_SELECTION  = "SELECT {0} FROM Creator.{1}{2}{3}";
        internal protected static readonly string TEMP_TABLE_RECORDS_ORDER  = "file_mark, code";
        internal protected static readonly string PROCESS_LOG_FILE_NAME     = "File_Transfer_Log.txt";
        internal protected static readonly string ERRORS_LOG_FILE_NAME      = "File_Transfer_Error.txt";
        internal protected static readonly string DEST_DIR_CREATION_ERROR   = "Destination Directory Error";
        internal protected static readonly string PROCESS_FINISHED_MESSAGE  = "File transfer process successfully completed";   // added on 28/11/2019
        
        internal protected static readonly string[] TableTransferStatus = { "START", "END" }; // added on 02/11/2021

        internal protected static readonly string FILE_TRANSFER_ERROR   = "FILE TRANSFER ERROR";
        internal protected static readonly string DEFAULT_DATA_SOURCE   = "medical";
        internal protected static readonly string GENERAL_DOC_DIRECTORY = "GENERALDOC"; // added on 07/11/2021
        internal protected static readonly string PRESETS_FILE_NAME     = "Reloc.ini";  // added on 10/07/2022

        internal protected const string TMP_FILE_TRANSFER_TABLE = "tmp_file_transfer";
        internal protected static readonly string PROCESS_STAGE = "Copying {0} files. Processed {1} files from {2}";

        internal protected const string TableProcessingState    = "Relocation"; // added on 02/11/2021

        internal protected const string REFER_DOC = "REF";
        internal protected const string OBLIG_DOC = "OBL";
        internal protected const string PICFORM   = "PICFORM";
        internal protected const string SCANFORM  = "SCANFORM";

        internal protected const string SELECT_IDENTITY = "SELECT @@IDENTITY";
        internal protected const string ASTERISK    = "*";
        internal protected const string ORDER_BY    = " ORDER BY ";

        public const int SUBFOLDER_DIVIDER  = 10000;
        private const char EQUAL    = '=';


        internal protected static string GetErrorMessage(string title, string exception, string innerExceptions)
        {
            return string.Format("{0}:\t{1}. {2}", title, exception, innerExceptions);
        }

        // overloaded
        internal protected static string GetErrorMessage(string title, string exception, string innerExceptions, int row)
        {
            return string.Format("Failed to transfer file {0} (row = {1}):\t{2}. {3}", title, row, exception, innerExceptions);
        }

        internal protected static void Update_Error_File(string error)
        {
            if (!string.IsNullOrEmpty(error))
            {
                using (StreamWriter outfile = new StreamWriter(ERRORS_LOG_FILE_NAME, true))
                {
                    outfile.Write(DateTime.Now.ToString() + ' ' + error + Environment.NewLine);
                }
            }
        }

        internal protected static void SetTime(string tableName, short state = 0)
        {
            string error = null;
            try
            {
                using (StreamWriter outfile = new StreamWriter(PROCESS_LOG_FILE_NAME, true))
                {
                    outfile.Write(string.Format("{0} of files {1} at: {2}", TableProcessingState, TableTransferStatus[state], DateTime.Now.ToString()) + Environment.NewLine);
                }
            }
            catch (FileNotFoundException ex)
            {
                error = ex.Message;
            }
            catch (IOException ex)
            {
                error = ex.Message;
            }
            catch (ArgumentException ex)
            {
                error = ex.Message;
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                    Update_Error_File(string.Format("Failed to write process time log: {0}", error));
                }
            }
        }

        internal protected static string GetParametersSet(string tableName = TMP_FILE_TRANSFER_TABLE)
        {
            string parameters;
            switch (tableName.ToLower())
            {
                case TMP_FILE_TRANSFER_TABLE:
                    parameters = TEMP_TAB_FILE_TRANSFER_FIELDS;
                    break;
                default:
                    parameters = string.Empty;
                    break;
            }

            return new string(parameters.Where(c => c != '\r' && c != '\n' && c != '\t' && c != ' ').ToArray()).Trim();
        }

        internal protected static bool GetPresets()
        {
            bool ret = false;
            string error = null, line;
            string[] KeyVal;

            try
            {
                if (File.Exists(PRESETS_FILE_NAME))
                {
                    ret = true;
                    using (StreamReader reader = new StreamReader(PRESETS_FILE_NAME))
                    {
                        while ((line = reader.ReadLine()) != null)
                        {
                            KeyVal = line.TrimEnd('\n').Trim().Split('=');
                            string Key = KeyVal[0];
                            string Val = KeyVal[1];
                            switch (Key)
                            {
                                case "SourceDocDirectory":
                                    Presets.SourceDocDirectory = Val;
                                    //Presets = Val;
                                    break;
                                case "TargetDocDirectory":
                                    Presets.TargetDocDirectory = Val;
                                    break;                                
                                case "TargetServer":
                                    Presets.TargetServer = Val;
                                    break;
                                case "TargetCatalog":
                                    Presets.TargetCatalog = Val;
                                    break;
                                  case "SplitLibrary":
                                    Presets.SplitLibrary = bool.Parse(Val);
                                    break;
                            } // end switch
                        } // end while
                        reader.Close();
                    } // end using
                } // end if
            } // end try
            catch (FileNotFoundException ex)
            {
                error = ex.Message;
            }
            catch (IOException ex)
            {
                error = ex.Message;
            }
            catch (ArgumentException ex)
            {
                error = ex.Message;
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                    Update_Error_File(string.Format("Failed to write presets: {0}", error));
                    ret = false;
                }
            }

            return ret;
        }
    }
}