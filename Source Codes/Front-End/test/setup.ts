// --- Polyfills (order matters) ---
import 'core-js/es6';
import 'reflect-metadata';

// Zone.js for Angular 2
import 'zone.js/dist/zone';
import 'zone.js/dist/long-stack-trace-zone';
import 'zone.js/dist/proxy';
import 'zone.js/dist/sync-test';
import 'zone.js/dist/jasmine-patch';
import 'zone.js/dist/async-test';
import 'zone.js/dist/fake-async-test';

// Nothing to export — this just makes polyfills available globally
