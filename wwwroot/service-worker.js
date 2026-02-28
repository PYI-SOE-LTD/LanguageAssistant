// Minimal service worker — makes the app installable as a PWA.
// The app requires live internet (Azure Speech + OpenAI), so no offline cache is used.
// All network requests fall through to the browser's default handling.

self.addEventListener('install', () => self.skipWaiting());
self.addEventListener('activate', event => event.waitUntil(self.clients.claim()));
