using System.Text;

namespace WebApiModels.Helpers
{
    public class StringWriterWithEncoding : StringWriter
    {
        #region Properties

        /// <summary>
        /// Overrides the default encoding type (UTF-16).
        /// </summary>
        public override Encoding Encoding => _encoding ?? base.Encoding;

        #endregion

        #region Readonlys

        private readonly Encoding _encoding;

        #endregion

        #region Constructor

        /// <summary>
        /// Default constructor.
        /// </summary>
        public StringWriterWithEncoding() { }

        /// <summary>
        /// Constructor which accepts a character encoding type.
        /// </summary>
        /// <param name="encoding">The character encoding type</param>
        public StringWriterWithEncoding(Encoding encoding)
        {
            _encoding = encoding;
        }

        #endregion
    }
}
