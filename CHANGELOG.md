# Changelog

## 0.4.0 (2025-12-01)

Full Changelog: [v0.3.0...v0.4.0](https://github.com/recursecenter/recurse-sdk-csharp/compare/v0.3.0...v0.4.0)

### Features

* **client:** additional methods for positional params ([6e0d597](https://github.com/recursecenter/recurse-sdk-csharp/commit/6e0d59720316aa3f0249d2e56834a451000ee6b9))


### Bug Fixes

* **internal:** don't format csproj files ([f26f264](https://github.com/recursecenter/recurse-sdk-csharp/commit/f26f264be782497c69aab4ddabfb9b40174f3e77))
* **internal:** install csharpier during ci lint phase ([aaab362](https://github.com/recursecenter/recurse-sdk-csharp/commit/aaab362ecedf967cbd2f3af88567b70c22caebca))
* **internal:** minor project fixes ([718e42f](https://github.com/recursecenter/recurse-sdk-csharp/commit/718e42f68e2073fe5a705a40c8fe5a0d7c411817))


### Chores

* **client:** change name of underlying properties for models and params ([977bb1c](https://github.com/recursecenter/recurse-sdk-csharp/commit/977bb1c3d70f07290a904c2b5f9f2b9fdfdc159b))
* **internal:** update release please config ([e7a42fd](https://github.com/recursecenter/recurse-sdk-csharp/commit/e7a42fd6cc6f54a0146550ec974d6826e53b204d))


### Refactors

* **internal:** remove abstract static methods ([43bd6a9](https://github.com/recursecenter/recurse-sdk-csharp/commit/43bd6a95ed4ec4c677f43bfed2ad81a88662f575))

## 0.3.0 (2025-11-19)

Full Changelog: [v0.2.0...v0.3.0](https://github.com/recursecenter/recurse-sdk-csharp/compare/v0.2.0...v0.3.0)

### ⚠ BREAKING CHANGES

* **client:** use `DateTimeOffset` instead of `DateTime`

### Features

* **client:** add `HttpResponse.ReadAsStream` method ([c899c08](https://github.com/recursecenter/recurse-sdk-csharp/commit/c899c08a7453852dc863e313aa165195efbc18d4))


### Bug Fixes

* **client:** use `DateTimeOffset` instead of `DateTime` ([7b9badd](https://github.com/recursecenter/recurse-sdk-csharp/commit/7b9badd21f0f24cadffed7e486339d1b927d2629))


### Chores

* **client:** deprecate some symbols ([0d11025](https://github.com/recursecenter/recurse-sdk-csharp/commit/0d11025e3f985cfe3dcac48adde5004101ab5bff))
* **internal:** codegen related update ([55dfa89](https://github.com/recursecenter/recurse-sdk-csharp/commit/55dfa891f8e079f31ea2cc485a43be6bdeade10a))
* **internal:** update release please config ([b7e6da4](https://github.com/recursecenter/recurse-sdk-csharp/commit/b7e6da47eebd732c5c65824416ef77027da4d814))


### Documentation

* **internal:** add warning about implementing interface ([45f1e02](https://github.com/recursecenter/recurse-sdk-csharp/commit/45f1e021643226b29ce31074724ef57d58106c1b))


### Refactors

* **client:** make unknown variants implicit ([2d520be](https://github.com/recursecenter/recurse-sdk-csharp/commit/2d520bee8d2e593ce4387b8d73394e311b6d0cc3))
* **client:** move some defaults out of `ClientOptions` ([ef21492](https://github.com/recursecenter/recurse-sdk-csharp/commit/ef2149257997e60b791debcf505ce85396e3e822))

## 0.2.0 (2025-11-11)

Full Changelog: [v0.1.0...v0.2.0](https://github.com/recursecenter/recurse-sdk-csharp/compare/v0.1.0...v0.2.0)

### ⚠ BREAKING CHANGES

* **client:** interpret null as omitted in some properties
* **client:** make models immutable

### Features

* **client:** add cancellation token support ([7983e40](https://github.com/recursecenter/recurse-sdk-csharp/commit/7983e40c65925f7d25f7587659fc729f8cfbc962))
* **client:** add response validation option ([731e271](https://github.com/recursecenter/recurse-sdk-csharp/commit/731e271f6b89160779a96c55a2752d8c1659109d))
* **client:** add retries support ([71bef43](https://github.com/recursecenter/recurse-sdk-csharp/commit/71bef4330ee152fba0f7738b0f527708bdf720b1))
* **client:** add some implicit operators ([79db15b](https://github.com/recursecenter/recurse-sdk-csharp/commit/79db15bd4d2e4e0228535b7a88a45628473fc611))
* **client:** add support for option modification ([58dbe6b](https://github.com/recursecenter/recurse-sdk-csharp/commit/58dbe6bdeb0029e51efb2c8de386cc3208035371))
* **client:** make models immutable ([059e562](https://github.com/recursecenter/recurse-sdk-csharp/commit/059e56243558720818a2856bfd70182bd4e546c3))
* **client:** refactor exceptions ([91e6e12](https://github.com/recursecenter/recurse-sdk-csharp/commit/91e6e122f038c5dcf363bbb4f094cfb119a9c475))
* **client:** refactor unions ([6b892d4](https://github.com/recursecenter/recurse-sdk-csharp/commit/6b892d470f68df7b36784bff893ac07d74216d32))
* **client:** send `User-Agent` header ([1003e6b](https://github.com/recursecenter/recurse-sdk-csharp/commit/1003e6b172daf4a3fc5d219790ae16e9967aac8c))
* **client:** send `X-Stainless-Arch` header ([8d40c56](https://github.com/recursecenter/recurse-sdk-csharp/commit/8d40c5685f9aac88419db831a170ab2cc9b3c278))
* **client:** send `X-Stainless-Lang` and `X-Stainless-OS` headers ([32c3f14](https://github.com/recursecenter/recurse-sdk-csharp/commit/32c3f149e06b75a8bef14ffe333c9d81c63764cd))
* **client:** send `X-Stainless-Package-Version` headers ([8b5abcd](https://github.com/recursecenter/recurse-sdk-csharp/commit/8b5abcde20cf76dff8a6037ef7315339240a3f6c))
* **client:** send `X-Stainless-Runtime` and `X-Stainless-Runtime-Version` ([d1d5ec1](https://github.com/recursecenter/recurse-sdk-csharp/commit/d1d5ec1e3bd950714a50598618d24b822b1e08e7))
* **client:** send `X-Stainless-Timeout` header ([dc6fee2](https://github.com/recursecenter/recurse-sdk-csharp/commit/dc6fee2535f2ce8a06c5b19b10ced01e5b13e1e8))
* **client:** support request timeout ([b270d47](https://github.com/recursecenter/recurse-sdk-csharp/commit/b270d4767f700726f03e6bb77fb828b37d525c87))
* **internal:** add dev container ([515c958](https://github.com/recursecenter/recurse-sdk-csharp/commit/515c95871a98027776c939c0d19c8301e12f8c18))


### Bug Fixes

* **client:** handle multiple auth options gracefully ([18b6e52](https://github.com/recursecenter/recurse-sdk-csharp/commit/18b6e529ddad2bf22192a7a377207b6e786b348c))
* **client:** interpret null as omitted in some properties ([8d84aac](https://github.com/recursecenter/recurse-sdk-csharp/commit/8d84aacf2e6928862407ca804bee281b6b93e39f))
* **internal:** minor bug fixes on model instantiation and union validation ([a7fe2b9](https://github.com/recursecenter/recurse-sdk-csharp/commit/a7fe2b9fd611b5bc7ad57bc38f42118359adf95d))
* **internal:** remove example csproj ([77eb4f2](https://github.com/recursecenter/recurse-sdk-csharp/commit/77eb4f2c6cf70b716fc3fb8443f92ab43b1a8c16))


### Performance Improvements

* **client:** optimize header creation ([6f1050e](https://github.com/recursecenter/recurse-sdk-csharp/commit/6f1050e869a7d0ad72f8a808c04a4c170453fa83))


### Chores

* **client:** simplify field validations ([731e271](https://github.com/recursecenter/recurse-sdk-csharp/commit/731e271f6b89160779a96c55a2752d8c1659109d))
* **internal:** add prism log file to gitignore ([343f2f2](https://github.com/recursecenter/recurse-sdk-csharp/commit/343f2f24de3bfcfe6fd00eb1202e383a07651556))
* **internal:** codegen related update ([94d314f](https://github.com/recursecenter/recurse-sdk-csharp/commit/94d314f3b41d1236d2792f7dc44b5ae9b0386c76))
* **internal:** codegen related update ([e9ac8a5](https://github.com/recursecenter/recurse-sdk-csharp/commit/e9ac8a51b64926a5370bc24ced613bffbff6ea59))
* **internal:** extract `ClientOptions` struct ([666ead0](https://github.com/recursecenter/recurse-sdk-csharp/commit/666ead09908053e3f2b9a1eb46248239aca865a8))
* **internal:** improve devcontainer ([7202cbd](https://github.com/recursecenter/recurse-sdk-csharp/commit/7202cbd0ae45d3237965444a1609fa8c55c48407))
* **internal:** minor improvements to csproj and gitignore ([9d6a35a](https://github.com/recursecenter/recurse-sdk-csharp/commit/9d6a35a981a6a69d2cc093ba28220ee9c20c8ca5))


### Documentation

* **client:** document `WithOptions` ([8bf8bb3](https://github.com/recursecenter/recurse-sdk-csharp/commit/8bf8bb33e0e10de68282b9caa93f47f1f5bfd173))
* **client:** document max retries ([bd9f35a](https://github.com/recursecenter/recurse-sdk-csharp/commit/bd9f35a0c37a83a3416cc17e648b6af114c2d217))
* **client:** document response validation ([41d652b](https://github.com/recursecenter/recurse-sdk-csharp/commit/41d652b992bc75af1ee7aa2ea80aa05d1a283ba8))
* **client:** document timeout option ([b553a3b](https://github.com/recursecenter/recurse-sdk-csharp/commit/b553a3be2f6c3c26ea9ffd180589e69b31af52c3))
* **client:** improve snippet formatting ([f40fc1a](https://github.com/recursecenter/recurse-sdk-csharp/commit/f40fc1a0be11a0ee348b5adca90b451e4f9e2423))
* **client:** separate comment content into paragraphs ([973f94f](https://github.com/recursecenter/recurse-sdk-csharp/commit/973f94f803464185d134aae4441eeff4f48c57eb))


### Refactors

* **client:** pass around `ClientOptions` instead of client ([7941df5](https://github.com/recursecenter/recurse-sdk-csharp/commit/7941df5b33e65df65205380a2ec9a850ca8c49e1))

## 0.1.0 (2025-09-09)

Full Changelog: [v0.0.1...v0.1.0](https://github.com/recursecenter/recurse-sdk-csharp/compare/v0.0.1...v0.1.0)

### Features

* **api:** update docs link ([541e86c](https://github.com/recursecenter/recurse-sdk-csharp/commit/541e86cde07b8e7e09d1e44ee3ac5759f5eaf18f))


### Chores

* configure new SDK language ([16c0697](https://github.com/recursecenter/recurse-sdk-csharp/commit/16c0697f1cf9e7d417906715fb97a10ade2d1731))
* update SDK settings ([6c4104f](https://github.com/recursecenter/recurse-sdk-csharp/commit/6c4104faf93eb5d5793f054ce853d674944a8801))
