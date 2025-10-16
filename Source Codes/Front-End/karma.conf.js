module.exports = function (config) {
    config.set({
      basePath: '',
      frameworks: ['jasmine', 'karma-typescript'],
      files: [
        { pattern: 'test/setup.ts' },       
        { pattern: 'app/**/*.ts' },
        { pattern: 'test/**/*.spec.ts' }
      ],
      preprocessors: {
        'test/setup.ts': ['karma-typescript'],
        'app/**/*.ts': ['karma-typescript'],
        'test/**/*.spec.ts': ['karma-typescript']
      },
      karmaTypescriptConfig: {
        compilerOptions: {
          target: "es5",
          module: "commonjs",
          moduleResolution: "node",
          experimentalDecorators: true,
          emitDecoratorMetadata: true
        },
        bundlerOptions: {
          addNodeGlobals: false,
          exclude: [],
          resolve: {
            directories: ["node_modules"]
          }
        }
      },
      reporters: ['spec'],                 
      browsers: ['ChromeHeadless'],
      singleRun: true,
      autoWatch: false,
      logLevel: config.LOG_INFO
    });
  };
  