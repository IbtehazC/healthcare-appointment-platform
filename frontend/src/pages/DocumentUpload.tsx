import { useState, useCallback } from 'react';
import { useDropzone } from 'react-dropzone';

interface UploadedFile {
  file: File;
  preview: string;
}

const DocumentUpload = () => {
  const [uploadedFile, setUploadedFile] = useState<UploadedFile | null>(null);
  const [processing, setProcessing] = useState(false);

  const onDrop = useCallback((acceptedFiles: File[]) => {
    if (acceptedFiles.length > 0) {
      const file = acceptedFiles[0];
      setUploadedFile({
        file,
        preview: URL.createObjectURL(file)
      });
    }
  }, []);

  const { getRootProps, getInputProps, isDragActive } = useDropzone({
    onDrop,
    accept: {
      'image/*': ['.png', '.jpg', '.jpeg'],
      'application/pdf': ['.pdf']
    },
    maxFiles: 1,
    maxSize: 10485760 // 10MB
  });

  const handleProcess = () => {
    setProcessing(true);
    // Simulate processing
    setTimeout(() => {
      setProcessing(false);
      alert('Document processed! (This is a demo - AI integration coming soon)');
    }, 2000);
  };

  const handleRemove = () => {
    if (uploadedFile) {
      URL.revokeObjectURL(uploadedFile.preview);
    }
    setUploadedFile(null);
    setProcessing(false);
  };

  return (
    <div>
      <div className="mb-6">
        <h2 className="text-3xl font-bold text-gray-900 mb-2">Upload Medical Document</h2>
        <p className="text-gray-600">Upload prescriptions, lab results, or insurance cards</p>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Upload Area */}
        <div>
          <div className="bg-white rounded-lg shadow p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Upload Document</h3>

            {!uploadedFile ? (
              <div
                {...getRootProps()}
                className={`border-2 border-dashed rounded-lg p-12 text-center cursor-pointer transition-colors ${
                  isDragActive
                    ? 'border-blue-500 bg-blue-50'
                    : 'border-gray-300 hover:border-gray-400'
                }`}
              >
                <input {...getInputProps()} />
                <div className="text-6xl mb-4">📄</div>
                {isDragActive ? (
                  <p className="text-blue-600 font-medium">Drop the file here...</p>
                ) : (
                  <>
                    <p className="text-gray-700 font-medium mb-2">
                      Drag & drop a file here, or click to select
                    </p>
                    <p className="text-sm text-gray-500">
                      Supported formats: JPG, PNG, PDF (Max 10MB)
                    </p>
                  </>
                )}
              </div>
            ) : (
              <div className="space-y-4">
                {/* File Preview */}
                <div className="border border-gray-200 rounded-lg p-4">
                  {uploadedFile.file.type.startsWith('image/') ? (
                    <img
                      src={uploadedFile.preview}
                      alt="Preview"
                      className="w-full h-64 object-contain rounded"
                    />
                  ) : (
                    <div className="flex items-center justify-center h-64 bg-gray-100 rounded">
                      <div className="text-center">
                        <div className="text-6xl mb-2">📄</div>
                        <p className="text-gray-600">{uploadedFile.file.name}</p>
                      </div>
                    </div>
                  )}
                </div>

                {/* File Info */}
                <div className="bg-gray-50 rounded-lg p-4">
                  <p className="text-sm text-gray-600 mb-1">
                    <span className="font-medium">File:</span> {uploadedFile.file.name}
                  </p>
                  <p className="text-sm text-gray-600">
                    <span className="font-medium">Size:</span>{' '}
                    {(uploadedFile.file.size / 1024 / 1024).toFixed(2)} MB
                  </p>
                </div>

                {/* Action Buttons */}
                <div className="flex gap-3">
                  <button
                    onClick={handleProcess}
                    disabled={processing}
                    className={`flex-1 px-6 py-3 rounded-lg font-medium transition-colors ${
                      processing
                        ? 'bg-gray-400 cursor-not-allowed'
                        : 'bg-blue-600 hover:bg-blue-700 text-white'
                    }`}
                  >
                    {processing ? 'Processing...' : 'Process Document'}
                  </button>
                  <button
                    onClick={handleRemove}
                    disabled={processing}
                    className="px-6 py-3 border-2 border-gray-300 rounded-lg font-medium hover:bg-gray-50 transition-colors"
                  >
                    Remove
                  </button>
                </div>
              </div>
            )}
          </div>
        </div>

        {/* Information Panel */}
        <div>
          <div className="bg-white rounded-lg shadow p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">How it Works</h3>
            <div className="space-y-4">
              <div className="flex items-start">
                <div className="flex-shrink-0 w-8 h-8 bg-blue-100 rounded-full flex items-center justify-center text-blue-600 font-semibold mr-3">
                  1
                </div>
                <div>
                  <h4 className="font-medium text-gray-900">Upload Document</h4>
                  <p className="text-sm text-gray-600">
                    Drag and drop or click to upload your prescription, lab result, or insurance card
                  </p>
                </div>
              </div>

              <div className="flex items-start">
                <div className="flex-shrink-0 w-8 h-8 bg-blue-100 rounded-full flex items-center justify-center text-blue-600 font-semibold mr-3">
                  2
                </div>
                <div>
                  <h4 className="font-medium text-gray-900">AI Processing</h4>
                  <p className="text-sm text-gray-600">
                    Our AI extracts text and structures the information automatically
                  </p>
                </div>
              </div>

              <div className="flex items-start">
                <div className="flex-shrink-0 w-8 h-8 bg-blue-100 rounded-full flex items-center justify-center text-blue-600 font-semibold mr-3">
                  3
                </div>
                <div>
                  <h4 className="font-medium text-gray-900">Review & Confirm</h4>
                  <p className="text-sm text-gray-600">
                    Review the extracted data and make any necessary corrections
                  </p>
                </div>
              </div>

              <div className="flex items-start">
                <div className="flex-shrink-0 w-8 h-8 bg-blue-100 rounded-full flex items-center justify-center text-blue-600 font-semibold mr-3">
                  4
                </div>
                <div>
                  <h4 className="font-medium text-gray-900">Auto-fill Profile</h4>
                  <p className="text-sm text-gray-600">
                    Confirmed information is automatically added to your medical profile
                  </p>
                </div>
              </div>
            </div>
          </div>

          <div className="bg-blue-50 border border-blue-200 rounded-lg p-4 mt-6">
            <h4 className="font-semibold text-blue-900 mb-2">Privacy & Security</h4>
            <p className="text-sm text-blue-800">
              Your documents are encrypted and stored securely. We comply with HIPAA regulations
              to protect your medical information.
            </p>
          </div>
        </div>
      </div>
    </div>
  );
};

export default DocumentUpload;
