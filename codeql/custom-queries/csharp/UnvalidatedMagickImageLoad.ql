/**
 * @name Unvalidated Magick.NET image load may allow image-bomb resource exhaustion
 * @description Flags Magick.NET image loads that occur without a preceding local validation call.
 * @kind problem
 * @problem.severity warning
 * @security-severity 7.5
 * @precision medium
 * @id cs/private-pdf-converter/unvalidated-magick-image-load
 * @tags security
 *       external/cwe/cwe-400
 *       external/cwe/cwe-770
 */

import csharp

private predicate isMagickImageCreation(ObjectCreation creation) {
  creation.getObjectType().hasFullyQualifiedName("ImageMagick", "MagickImage")
}

private predicate isValidationCall(MethodCall call) {
  call.getTarget().hasFullyQualifiedName("PrivatePdfConverter.Services", "ImageSecurityService", "TryValidateImage")
}

private predicate hasPriorValidation(ObjectCreation creation) {
  exists(Callable scope, MethodCall validation |
    scope = creation.getEnclosingCallable() and
    validation.getEnclosingCallable() = scope and
    isValidationCall(validation) and
    validation.getLocation().strictlyBefore(creation.getLocation())
  )
}

from ObjectCreation creation
where
  isMagickImageCreation(creation) and
  not hasPriorValidation(creation)
select
  creation,
  "Magick.NET image data is loaded here without a preceding call to ImageSecurityService.TryValidateImage(...). This can enable image-bomb resource exhaustion from attacker-controlled files."

