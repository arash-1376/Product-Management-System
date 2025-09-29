const path = require('path');
const HtmlWebpackPlugin = require('html-webpack-plugin');

module.exports = {
  // Entry point of the application
  entry: './src/index.tsx',
  
  // Output configuration
  output: {
    path: path.resolve(__dirname, 'dist'),
    filename: 'bundle.js',
    clean: true, // Clean the output directory before emit
  },
  
  // Module resolution
  resolve: {
    extensions: ['.tsx', '.ts', '.js', '.jsx'],
  },
  
  // Module rules for different file types
  module: {
    rules: [
      {
        // Handle TypeScript and JavaScript files
        test: /\.(ts|tsx|js|jsx)$/,
        exclude: /node_modules/,
        use: {
          loader: 'ts-loader',
          options: {
            transpileOnly: true,
            compilerOptions: {
              noEmit: true,
            },
          },
        },
      },
      {
        // Handle CSS files
        test: /\.css$/,
        use: ['style-loader', 'css-loader'],
      },
    ],
  },
  
  // Plugins
  plugins: [
    // Generate HTML file with the bundle
    new HtmlWebpackPlugin({
      template: './public/index.html',
      filename: 'index.html',
    }),
  ],
  
  // Development server configuration
  devServer: {
    static: {
      directory: path.join(__dirname, 'public'),
    },
    compress: true,
    port: 3000,
    open: true,
    hot: true,
    historyApiFallback: true, // Enable client-side routing
    client: {
      overlay: false, // Disable error overlay
    },
    devMiddleware: {
      writeToDisk: false,
    },
  },
  
  // Development mode
  mode: 'development',
  
  // Source maps for debugging
  devtool: 'source-map',
};
