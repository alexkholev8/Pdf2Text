using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;

namespace Pdf2Text
{
    public partial class Form1 : Form
    {
        private const string PDF_DIRECTORY  = "_TEST_PDF";  // "_TEST";  // "_TEST_KAV"; // "TestPDF"; // "StoragePDF";
        private const string PDF_PATTERN    = "*.pdf";
        private const string INTRODUCTION   = "\n\n\n\n\n             Please select PDF file\n             from the dropdown list\n             to see its content here";
        private const string REGEX          = @"[\p{IsHebrew}.\s]+";   // @"[\p{IsHebrew}\s]+";
        private const string REGEX_DATE     = @"\d{2,}/\d{2,}/\d{2,}";
        private const string REGEX_PHONE    = @"\d{2,}[-]\d+";
        private const string REGEX_INFO     = // @"\d{2,}/\d{2,}/\d{2,}[\s]\d{9,11}[\s][\p{IsHebrew}\s]+"; 
                                              @"\d{2,}/\d{2,}/\d{2,}[\s]\d{9}[\s][{IsHebrew}]+[\s][\p{IsHebrew}]+[\s][\p{IsHebrew}]+";
        private const char SPACE = ' ';
        private const char NBSP = '\n';

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FillFilesList(PDF_DIRECTORY);
            chkBoxRtl.Checked = false;
            chkBoxSize.Checked = false;
            chkBoxSize.Enabled = false;
            txtRichContent.ZoomFactor = 3;
            txtRichContent.LanguageOption = RichTextBoxLanguageOptions.DualFont | RichTextBoxLanguageOptions.AutoFont | RichTextBoxLanguageOptions.AutoFontSizeAdjust;
            txtRichContent.ForeColor = Color.Gray;
            txtRichContent.Text = INTRODUCTION;
        }

        private void FillFilesList(string directoryPDF)
        {
            string error = null;
            cmbFilesList.Items.Clear();

            try
            {
                string[] PDFfiles = Directory.GetFiles(directoryPDF, PDF_PATTERN);
                if (PDFfiles != null && PDFfiles.Length != 0)
                {
                    foreach (string pdfFile in PDFfiles)
                    {
                        if (File.Exists(pdfFile))
                        {
                            FileInfo fileInfo = new FileInfo(pdfFile);
                            cmbFilesList.Items.Add(fileInfo.Name);
                        }
                    }
                }
            }
            catch (DirectoryNotFoundException ex)
            {
                error = ex.Message;
            }
            catch (FileNotFoundException ex)
            {
                error = ex.Message;
            }
            catch (IOException ex)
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
                    MessageBox.Show(error);
                }
            }
        }

        private void cmbFilesList_SelectedIndexChanged(object sender, EventArgs e)
        {
            string pdfFile = ((ComboBox)sender).Text;
            ShowTextPDF(pdfFile);
        }

        private void ShowTextPDF(string pdfFile)
        {
            //const string REGEX = @"\s+[\p{IsHebrew}]{2,}\s[\p{IsHebrew}]{2,}\s+";
            string error = null;
            string pdfDirectory = PDF_DIRECTORY;
            string pdfFileName = Path.Combine(pdfDirectory, pdfFile);
            chkBoxSize.Enabled = true;
            StringBuilder sb = new StringBuilder();
            StringBuilder sb1 = new StringBuilder();
            StringBuilder sb2 = new StringBuilder();
            bool toBreak = false;
            string user = null;

            try
            {
                PdfReader reader = new PdfReader(pdfFileName);
                if (reader != null)
                {
                    int pages = reader.NumberOfPages;
                    string text = null;
                    
                    if (pages > 0)
                    {
                        ITextExtractionStrategy strategy = new SimpleTextExtractionStrategy();
                        for (int page = 1; page <= pages; page++)
                        {
                            if (toBreak)
                                break;

                            text = PdfTextExtractor.GetTextFromPage(reader, page, strategy);
                            if (!string.IsNullOrEmpty(text))
                            {
                                // ADDED 4 TEST
                                string test = FastCheckName(text);
                                if (!string.IsNullOrEmpty(test))
                                {
                                    lblUserName.Text = test;
                                    MessageBox.Show(test);
                                    break;  // ENABLED TEMPORARY
                                }
                                // END TEST
                                string[] tempArray = text.Split(NBSP/*, ':'*/);
                                foreach (string item in tempArray)
                                {
                                //  string elem = item.TrimStart(SPACE);
                                    if (string.IsNullOrEmpty(item) || string.IsNullOrWhiteSpace(item))
                                        continue;
              
                                    Match match = Regex.Match(item, REGEX, RegexOptions.RightToLeft);
                                    Match match1 = Regex.Match(item, REGEX_PHONE, RegexOptions.RightToLeft);
                                    if (match.Success)
                                    {
                                        bool isEmptyMatch = (string.IsNullOrEmpty(match.Value) || string.IsNullOrWhiteSpace(match.Value));
                                        string value = Reverse(match.Value);
                                        // string alter = item.Replace(match.Value, value);    // Reverse(item);
                                        string alter = (isEmptyMatch) ? Reverse(item) : item.Replace(match.Value, value);
                                        if (IsUserNameString(alter, ref user))
                                        {
                                            toBreak = true;
                                            break;
                                        }
                                        //if ((user = CheckName(alter)) != null)    // TEST
                                        //{
                                        //    toBreak = true;
                                        //    break;
                                        //}
                                        sb.Append(alter/*value*/);
                                        sb.Append(NBSP);
                                        //sb.Append(NBSP);
                                        
                                        sb1.Append(value + SPACE);
                                        sb2.Append(alter + SPACE);
                                    }
                                    else if (match1.Success)
                                    {
                                        // string value = GetPhone(match1.Value);
                                        // string alter = item.Replace(match.Value, value);
                                        /*
                                        sb1.Append(item + SPACE);
                                        sb2.Append(item + SPACE);
                                        sb.Append(item);
                                        sb.Append(NBSP);
                                        */
                                    }
                                    else
                                    {
                                        sb.Append(item);
                                        sb.Append(SPACE);
                                        // sb.Append(NBSP);
                                    }
                                }
                                sb.AppendFormat("\n\n[Page {0}]\n\n", page);
                            }
                        }
                    }
                    reader.Close();
                    reader = null;
                }
            }
            catch (PdfException ex)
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
                    MessageBox.Show(error);
                }
            }

            txtRichContent.ZoomFactor = chkBoxSize.Checked ? 2 : 1;
            txtRichContent.ForeColor = Color.Black;
            txtRichContent.Text = sb.ToString();          
            lblUserName.Text = (toBreak) ? user : CheckName(txtRichContent.Text);    // DISABLED 4 TEST
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            string pdfFile = cmbFilesList.Text;
            ShowTextPDF(pdfFile);
        }

        private void chkBoxRtl_CheckedChanged(object sender, EventArgs e)
        {
            txtRichContent.RightToLeft = ((CheckBox)sender).Checked ? RightToLeft.Yes : RightToLeft.No;
            if (chkBoxSize.Checked)
            {
                chkBoxSize.Checked = false;
            }

            string text = txtRichContent.Text;
            txtRichContent.Text = CheckText(text) ?? string.Empty;
        }

        private void chkBoxSize_CheckedChanged(object sender, EventArgs e)
        {
            txtRichContent.ZoomFactor = ((CheckBox)sender).Checked ? 2 : 1;
        }

        private string Reverse(string source)
        {
            int len = source.Length;
            if (len <= 1)
            {
                return source;
            }
            string[] strArray = source.Split(new char [] {SPACE}, StringSplitOptions.RemoveEmptyEntries);
            if (strArray == null || strArray.Length == 0)
            {
                return source;
            }

            string REGEXP = @"[\p{IsHebrew}]+";
            for (int i = 0; i < strArray.Length; i++)
            {
                Match match = Regex.Match(strArray[i], REGEXP);
                if (match.Success)
                {
                    StringBuilder sb = new StringBuilder(string.Empty);
                    char[] array = strArray[i].ToCharArray();
                    //for (int j = array.Length - 1; j >= 0; j--)
                    //{
                    //    sb.Append(array[j]);
                    //}
                    Array.Reverse(array);
                    strArray[i] = string.Join(string.Empty, array);
                }
            }

            //StringBuilder sb = new StringBuilder(string.Empty);
            //char[] array = source.ToCharArray();
            //for (int i = array.Length - 1; i >= 0; i--)
            //{
            //    sb.Append(array[i]);
            //}

            //return sb.ToString();
            Array.Reverse(strArray);
            //strArray.Reverse<string>();
            return string.Join(" ", strArray);
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            string test_name = //"01/01/1933 006042345 כהן רחל";
                               //  ": הנדו\0 קסלר  עודד     ת.ז. 040304388  ";
                               "דרכון 78601671502";
            test_name = test_name.Trim();
            const string REGEXP = // @"[\p{IsHebrew}]+[\s][\p{IsHebrew}]+";    // works!!!
                                    @"\d{2,}/\d{2,}/\d{2,}[\s]\d{9}[\s][\p{IsHebrew}\s]+";
            const string REGEXPR1 = @"\d{9}\sת.ז.[\p{IsHebrew}\s]+[\p{IsHebrew}\s]+";
            const string REGEXPR2 = @"[\p{IsHebrew}]{2,}[\s]+[\p{IsHebrew}]{2,}";
            const string REGEXPR3 = @"[\p{IsHebrew}\s]+ת.ז.\s\d{9}";
            const string REGEXPR4 = @"דרכון[\s]\d{11}";

            Match match = Regex.Match(test_name, REGEXPR4, RegexOptions.RightToLeft);
            if (match.Success)
            {
                string matched = match.Value;
                MessageBox.Show(matched);
                //match = Regex.Match(matched, REGEXPR2);
                //if (match.Success)
                //{
                //    MessageBox.Show(match.Value);
                //}
            }
            else
            {
                MessageBox.Show("No Matches");
            }    
            
            //string test_date = "4102/20/21";
            //string test_phon = "20-322-2233";

            //if (match.Success)
            //{
            //    MessageBox.Show(Reverse(match.Value));
            //}
            //else
            //{
            //    MessageBox.Show("No Matches");
            //}
            //Match match = Regex.Match(test_date, REGEX_DATE);
            //if (match.Success)
            //{
            //    MessageBox.Show(Reverse(match.Value));
            //}
            //else
            //{
            //    MessageBox.Show("No Matches");
            //}

            //match = Regex.Match(test_phon, REGEX_PHONE);
            //if (match.Success)
            //{
            //    MessageBox.Show(GetPhone(test_phon));
            //}
            //else
            //{
            //    MessageBox.Show("No Matches");
            //}
        }

        private string GetPhone(string phone)
        {
            string[] parts = phone.Split('-');
            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = Reverse(parts[i]);
            }

            //parts[0] = Reverse(parts[0]);
            //parts[1] = Reverse(parts[1]);

            return string.Join("-", parts);
        }

        private string CheckText(string text)
        {
            string ret = null;
            if (string.IsNullOrEmpty(text))
                return ret;

            Match match = Regex.Match(text, REGEX_PHONE);
            if (match.Success)
            {
                ret = text.Replace(match.Value, Reverse(GetPhone(match.Value)));
            }

            return ret;
        }

        private static string CheckName(string text)
        {
            string ret = null;
            if (string.IsNullOrEmpty(text))
                return ret;
            const string REGEXP = @"\d{2,}/\d{2,}/\d{2,}[\s]\d{9}[\s][\p{IsHebrew}]+[\s][\p{IsHebrew}]+[\s]{0,}[\p{IsHebrew}]{0,}";
            const string REGEXP1 = @"דרכון[\s]\d{11}";
            const string REGEXP2 = @"\d{2,}/\d{2,}/\d{2,}[\s][A-Za-z]+[\s]+[A-Za-z]+";
            const string REGEXP3 = @"[A-Za-z]+[\s]+[A-Za-z]+";

            Match match = Regex.Match(text, REGEXP, RegexOptions.RightToLeft);
            if (match.Success)
            {
                ret = match.Value;
                int index = ret.IndexOf(NBSP);
                if (index != -1)
                    ret = ret.Remove(index);
                match = Regex.Match(ret, @"[\p{IsHebrew}]+[\s][\p{IsHebrew}]+[\s]{0,}[\p{IsHebrew}]{0,}", RegexOptions.RightToLeft);
                if (match.Success)
                {
                    ret = match.Value;
                }
            }
            else
            {
                match = Regex.Match(text, REGEXP1, RegexOptions.RightToLeft);
                if (match.Success)
                {
                    match = Regex.Match(text, REGEXP2);
                    if (match.Success)
                    {
                        ret = match.Value;
                        match = Regex.Match(ret, REGEXP3);
                        if (match.Success)
                        {
                            ret = match.Value;
                            match = Regex.Match(ret, REGEXP3);
                            if (match.Success)
                            {
                                ret = match.Value;
                            }
                        }
                    }
                }
            }

            return ret;
        }

        private bool IsUserNameString(string source, ref string userName)
        {
            bool matched = false;
            const string REGEXPR1 = @"[\p{IsHebrew}\s]+ת.ז.\s\d{9}";
            const string REGEXPR2 = @"[\p{IsHebrew}]{2,}[\s]+[\p{IsHebrew}]{2,}";
            Match match = Regex.Match(source, REGEXPR1, RegexOptions.RightToLeft);
            matched = match.Success;
            if (matched)
            {
                userName = match.Value;
                if (!string.IsNullOrEmpty(userName) && !string.IsNullOrWhiteSpace(userName))
                {
                    match = Regex.Match(userName, REGEXPR2, RegexOptions.RightToLeft);
                    matched = match.Success;
                    if (matched)
                    {
                        userName = match.Value ?? string.Empty;
                    }
                }

            }

            return matched;
        }

        private string FastCheckName(string text)
        {
            string ret = null;
            if (string.IsNullOrEmpty(text))
                return ret;
            text = text.Replace("\' ", "\'");

            //const string REGEXP   = @"\d{2,}/\d{2,}/\d{2,}[\s]\d{9}[\s][\p{IsHebrew}]+[\s][\p{IsHebrew}]+[\s][\p{IsHebrew}]{0,}";
            //const string REGEXP   = @"\d{9}[\s][\p{IsHebrew}]+[\s][\p{IsHebrew}]+[\s][\p{IsHebrew}]{0,}";
            const string REGEXP = @"[\p{IsHebrew} -':\s]+\s:\sהנפמ אפור : הלוח םש\s\d{9}";
                                      //@"[\p{IsHebrew}]{0,}[\s]{0,}[\p{IsHebrew}]+[\s][\p{IsHebrew} -']+\s:\sהנפמ אפור : הלוח םש\s\d{9}"; // @"[:\s][\p{IsHebrew}]+[\s][\p{IsHebrew}]+[\s]{0,}[\p{IsHebrew}]{0,}[\s:]\d{9}";
            const string REGEXPR    = @"\d{2,}/\d{2,}/\d{2,}[\s]\d{9}[\s][\p{IsHebrew} '-]+[\s][\p{IsHebrew} '-]+[\s]{0,}[\p{IsHebrew}]{0,}";
            const string REGEXP1    = @"ןוכרד[\s]\d{11}";  // @"דרכון[\s]\d{11}";
            const string REGEXP2    = @"\d{2,}/\d{2,}/\d{2,}[\s][A-Za-z]+[\s]+[A-Za-z]+";
            const string REGEXP3    = @"[A-Za-z]+[\s]+[A-Za-z]+";
            int pos = -1;
            string substr = null;
            StringBuilder sb = new StringBuilder();

            Match test = Regex.Match(text, @"\d{9}");
            if (test.Success)
            {
                ret = test.Value;
            }

            if (text.Contains("תיגולוטיצ הקידב"))
            {
                /// MessageBox.Show(Reverse("תיגולוטיצ הקידב"));
            }
            else if (text.Contains("תיגולותפ הקידב"))
            {
                // MessageBox.Show(Reverse("תיגולותפ הקידב"));
            }
            Match match = Regex.Match(text, REGEXP/*R*/ , RegexOptions.RightToLeft);
            if (match.Success)
            {
                ret = match.Value;
                match = Regex.Match(ret, @"[\p{IsHebrew}]{0,}[\s]{0,}[\p{IsHebrew}]+\s[\p{IsHebrew} '-]+\s");
                if (match.Success)
                {
                    ret = match.Value.Trim('\n', '\t').Trim();
                }
            }
            else
            {
                match = Regex.Match(text, REGEXP1, RegexOptions.RightToLeft);
                if (match.Success)
                {
                    match = Regex.Match(text, REGEXP2);
                    if (match.Success)
                    {
                        ret = match.Value;
                        match = Regex.Match(ret, REGEXP3);
                        if (match.Success)
                        {
                            ret = match.Value;
                            match = Regex.Match(ret, REGEXP3);
                            if (match.Success)
                            {
                                ret = match.Value;
                            }
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(ret))
            {
                ret = Reverse(ret);
                if (ret.Contains("\'"))
                {
                    pos = ret.IndexOf("\'");
                    if (pos != -1)
                    {
                        substr = ret.Substring(pos + 2);
                        ret = ret.Remove(pos).Insert(0, "\'").Insert(0, substr).Trim();
                    }
                }
                else if (ret.Contains("-"))
                {
                    pos = ret.IndexOf("-");
                    if (pos != -1)
                    {
                        substr = ret.Substring(pos + 2);
                        ret = ret.Remove(pos).Insert(0, "-").Insert(0, substr).Trim();
                    }
                }
            }

            return ret;
        }
    }
}
