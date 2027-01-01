using System;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace BidrumStar.Playing
{
    /// <summary>Displays the cover image of a song, fit into the parent without stretching it.</summary>
    [RequireComponent(typeof(RawImage), typeof(AspectRatioFitter))]
    public class ChartPlayerCoverImage : MonoBehaviour
    {
        private RawImage _image;
        private AspectRatioFitter _fitter;
        private string _url;
        private UnityWebRequest _request;
        private Texture2D _texture;

        private void Awake()
        {
            _image = GetComponent<RawImage>();
            _image.enabled = false;
            _fitter = GetComponent<AspectRatioFitter>();
        }

        /// <summary>Call this every frame.</summary>
        /// <param name="url">The file path or URL of the image to display, or null to display nothing.</param>
        public void Render(string url)
        {
            if (_url != url)
            {
                Load(url);
            }

            if (_request is { isDone: true })
            {
                FinishLoading();
            }

            _image.enabled = _texture != null;
        }

        private void OnDestroy()
        {
            Clear();
        }

        private void Load(string url)
        {
            Clear();
            _url = url;
            if (url != null)
            {
                // Special characters in a file path should be escaped
                _request = UnityWebRequestTexture.GetTexture(new Uri(url), nonReadable: true);
                _request.SendWebRequest();
            }
        }

        private void FinishLoading()
        {
            if (_request.result == UnityWebRequest.Result.Success)
            {
                _texture = DownloadHandlerTexture.GetContent(_request);
                _image.texture = _texture;
                _fitter.aspectRatio = (float)_texture.width / _texture.height;
            }
            else
            {
                Debug.LogError($"Failed to load the cover image: {_url}\n{_request.error}", this);
            }

            _request.Dispose();
            _request = null;
        }

        private void Clear()
        {
            _request?.Dispose();
            _request = null;
            if (_texture != null)
            {
                Destroy(_texture);
                _texture = null;
            }
        }
    }
}
