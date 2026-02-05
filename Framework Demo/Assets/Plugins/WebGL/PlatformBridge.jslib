var WebglPlugin = {
  JS_CopyToClipboard: function(str) {
    var text = UTF8ToString(str);
    if (navigator.clipboard && navigator.clipboard.writeText) {
        navigator.clipboard.writeText(text).then(function() {
            console.log('Clipboard write successful');
        }, function(err) {
            console.error('Clipboard write failed', err);
        });
    } else {
        // Fallback
        var input = document.createElement("input");
        input.value = text;
        document.body.appendChild(input);
        input.select();
        document.execCommand("copy");
        document.body.removeChild(input);
    }
  },

  JS_GetDeviceID: function() {
    var deviceId = "webgl_unknown_device_id";
    try {
        var key = "unity_webgl_device_id";
        var stored = localStorage.getItem(key);
        if (!stored) {
            stored = 'webgl_' + Date.now() + '_' + Math.random();
            localStorage.setItem(key, stored);
        }
        deviceId = stored;
    } catch(e) {
        console.warn("Cannot access localStorage for device ID");
    }

    var bufferSize = lengthBytesUTF8(deviceId) + 1;
    var buffer = _malloc(bufferSize);
    stringToUTF8(deviceId, buffer, bufferSize);
    return buffer;
  }
};

mergeInto(LibraryManager.library, WebglPlugin);
